using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using TcsSplitwiseGenerator.Data;
using TcsSplitwiseGenerator.Models;
using TcsSplitwiseGenerator.Services;
using TcsSplitwiseGenerator.ViewModels;

namespace TcsSplitwiseGenerator.Controllers;

public class GroupsController(SplitwiseDbContext db, SettlementService settlementService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var groups = await db.Groups
            .Include(group => group.Members)
            .Include(group => group.Expenses)
            .OrderByDescending(group => group.CreatedAt)
            .ToListAsync();

        return View(groups);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name, string? purpose)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Flash"] = "Group name is required.";
            return RedirectToAction(nameof(Index));
        }

        var group = new SplitGroup
        {
            Name = name.Trim(),
            Purpose = purpose?.Trim()
        };

        db.Groups.Add(group);
        await db.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = group.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var group = await LoadGroup(id);
        if (group is null)
        {
            return NotFound();
        }

        return View(BuildDetailsViewModel(group));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMember(int groupId, [Bind(Prefix = "AddMember")] AddMemberInput input)
    {
        var groupExists = await db.Groups.AnyAsync(group => group.Id == groupId);
        if (!groupExists)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            TempData["Flash"] = "Please enter a valid member name and email.";
            return RedirectToAction(nameof(Details), new { id = groupId });
        }

        db.Members.Add(new Member
        {
            SplitGroupId = groupId,
            Name = input.Name.Trim(),
            Email = input.Email?.Trim()
        });

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = groupId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddExpense(int groupId, [Bind(Prefix = "AddExpense")] AddExpenseInput input)
    {
        var group = await LoadGroup(groupId);
        if (group is null)
        {
            return NotFound();
        }

        input.ParticipantMemberIds = input.ParticipantMemberIds.Distinct().ToList();

        if (!ModelState.IsValid || input.ParticipantMemberIds.Count == 0)
        {
            TempData["Flash"] = "Expense needs a title, amount, payer, and at least one participant.";
            return RedirectToAction(nameof(Details), new { id = groupId });
        }

        var memberIds = group.Members.Select(member => member.Id).ToHashSet();
        if (!memberIds.Contains(input.PaidByMemberId) || input.ParticipantMemberIds.Any(id => !memberIds.Contains(id)))
        {
            TempData["Flash"] = "Expense members must belong to this group.";
            return RedirectToAction(nameof(Details), new { id = groupId });
        }

        var shares = BuildEqualShares(input.Amount, input.ParticipantMemberIds);
        db.Expenses.Add(new Expense
        {
            SplitGroupId = groupId,
            PaidByMemberId = input.PaidByMemberId,
            Title = input.Title.Trim(),
            Amount = input.Amount,
            Category = input.Category,
            ExpenseDate = input.ExpenseDate,
            Shares = shares
        });

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = groupId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteExpense(int groupId, int expenseId)
    {
        var expense = await db.Expenses.FirstOrDefaultAsync(item => item.Id == expenseId && item.SplitGroupId == groupId);
        if (expense is not null)
        {
            db.Expenses.Remove(expense);
            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Details), new { id = groupId });
    }

    public IActionResult Error()
    {
        return View();
    }

    public async Task<IActionResult> ExportCsv(int id)
    {
        var group = await LoadGroup(id);
        if (group is null)
        {
            return NotFound();
        }

        var csv = new StringBuilder();
        csv.AppendLine("Date,Title,Category,Paid By,Participants,Amount");

        foreach (var expense in group.Expenses.OrderBy(expense => expense.ExpenseDate))
        {
            var participants = string.Join(" | ", expense.Shares.Select(share => share.Member?.Name).Where(name => !string.IsNullOrWhiteSpace(name)));
            csv.AppendLine(string.Join(",",
                Escape(expense.ExpenseDate.ToString("yyyy-MM-dd")),
                Escape(expense.Title),
                Escape(expense.Category),
                Escape(expense.PaidByMember?.Name ?? string.Empty),
                Escape(participants),
                expense.Amount.ToString("0.00")));
        }

        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", $"{Slug(group.Name)}-expenses.csv");
    }

    private async Task<SplitGroup?> LoadGroup(int id)
    {
        return await db.Groups
            .Include(group => group.Members.OrderBy(member => member.Name))
            .Include(group => group.Expenses)
                .ThenInclude(expense => expense.PaidByMember)
            .Include(group => group.Expenses)
                .ThenInclude(expense => expense.Shares)
                    .ThenInclude(share => share.Member)
            .FirstOrDefaultAsync(group => group.Id == id);
    }

    private GroupDetailsViewModel BuildDetailsViewModel(SplitGroup group)
    {
        var balances = settlementService.CalculateBalances(group);
        return new GroupDetailsViewModel
        {
            Group = group,
            Balances = balances,
            SettlementPlan = settlementService.BuildSettlementPlan(balances),
            TotalSpend = group.Expenses.Sum(expense => expense.Amount)
        };
    }

    private static List<ExpenseShare> BuildEqualShares(decimal amount, IReadOnlyList<int> participantIds)
    {
        var baseShare = Math.Round(amount / participantIds.Count, 2, MidpointRounding.AwayFromZero);
        var shares = participantIds
            .Select(memberId => new ExpenseShare { MemberId = memberId, AmountOwed = baseShare })
            .ToList();

        shares[^1].AmountOwed += amount - shares.Sum(share => share.AmountOwed);
        return shares;
    }

    private static string Escape(string value)
    {
        return $"\"{value.Replace("\"", "\"\"")}\"";
    }

    private static string Slug(string value)
    {
        var chars = value
            .ToLowerInvariant()
            .Select(character => char.IsLetterOrDigit(character) ? character : '-')
            .ToArray();

        return string.Join('-', new string(chars).Split('-', StringSplitOptions.RemoveEmptyEntries));
    }
}
