using System.ComponentModel.DataAnnotations;
using TcsSplitwiseGenerator.Models;

namespace TcsSplitwiseGenerator.ViewModels;

public class GroupDetailsViewModel
{
    public SplitGroup Group { get; set; } = new();

    public AddMemberInput AddMember { get; set; } = new();

    public AddExpenseInput AddExpense { get; set; } = new();

    public List<MemberBalance> Balances { get; set; } = [];

    public List<SettlementTransfer> SettlementPlan { get; set; } = [];

    public decimal TotalSpend { get; set; }
}

public class AddMemberInput
{
    [Required, StringLength(60)]
    public string Name { get; set; } = string.Empty;

    [EmailAddress, StringLength(120)]
    public string? Email { get; set; }
}

public class AddExpenseInput
{
    [Required, StringLength(90)]
    public string Title { get; set; } = string.Empty;

    [Range(0.01, 1_000_000)]
    public decimal Amount { get; set; }

    [Required]
    public int PaidByMemberId { get; set; }

    [Required]
    public string Category { get; set; } = "General";

    public DateOnly ExpenseDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public List<int> ParticipantMemberIds { get; set; } = [];
}

public record MemberBalance(int MemberId, string Name, decimal Paid, decimal Owes, decimal Net);

public record SettlementTransfer(string From, string To, decimal Amount);
