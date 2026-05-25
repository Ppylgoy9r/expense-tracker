using System.ComponentModel.DataAnnotations;

namespace TcsSplitwiseGenerator.Models;

public class Expense
{
    public int Id { get; set; }

    [Required, StringLength(90)]
    public string Title { get; set; } = string.Empty;

    [Range(0.01, 1_000_000)]
    public decimal Amount { get; set; }

    public DateOnly ExpenseDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public string Category { get; set; } = "General";

    public int SplitGroupId { get; set; }

    public SplitGroup? SplitGroup { get; set; }

    public int PaidByMemberId { get; set; }

    public Member? PaidByMember { get; set; }

    public List<ExpenseShare> Shares { get; set; } = [];
}
