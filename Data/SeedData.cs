using TcsSplitwiseGenerator.Models;

namespace TcsSplitwiseGenerator.Data;

public static class SeedData
{
    public static void Initialize(SplitwiseDbContext db)
    {
        if (db.Groups.Any())
        {
            return;
        }

        var group = new SplitGroup
        {
            Name = "Hyderabad Trip",
            Purpose = "Demo group for travel, food, and cab splits",
            Members =
            [
                new Member { Name = "Aarav", Email = "aarav@example.com" },
                new Member { Name = "Diya", Email = "diya@example.com" },
                new Member { Name = "Kabir", Email = "kabir@example.com" }
            ]
        };

        db.Groups.Add(group);
        db.SaveChanges();

        var aarav = group.Members.Single(member => member.Name == "Aarav");
        var diya = group.Members.Single(member => member.Name == "Diya");
        var kabir = group.Members.Single(member => member.Name == "Kabir");

        db.Expenses.AddRange(
            BuildExpense(group.Id, aarav.Id, "Airport cab", 1800m, "Travel", [aarav.Id, diya.Id, kabir.Id]),
            BuildExpense(group.Id, diya.Id, "Team dinner", 2400m, "Food", [aarav.Id, diya.Id, kabir.Id])
        );

        db.SaveChanges();
    }

    private static Expense BuildExpense(int groupId, int paidByMemberId, string title, decimal amount, string category, int[] participantIds)
    {
        var baseShare = Math.Round(amount / participantIds.Length, 2, MidpointRounding.AwayFromZero);
        var shares = participantIds
            .Select(memberId => new ExpenseShare { MemberId = memberId, AmountOwed = baseShare })
            .ToList();

        shares[^1].AmountOwed += amount - shares.Sum(share => share.AmountOwed);

        return new Expense
        {
            SplitGroupId = groupId,
            PaidByMemberId = paidByMemberId,
            Title = title,
            Amount = amount,
            Category = category,
            ExpenseDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-1)),
            Shares = shares
        };
    }
}
