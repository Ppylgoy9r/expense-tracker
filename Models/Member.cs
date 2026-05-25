using System.ComponentModel.DataAnnotations;

namespace TcsSplitwiseGenerator.Models;

public class Member
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = string.Empty;

    [EmailAddress, StringLength(120)]
    public string? Email { get; set; }

    public int SplitGroupId { get; set; }

    public SplitGroup? SplitGroup { get; set; }

    public List<Expense> PaidExpenses { get; set; } = [];

    public List<ExpenseShare> Shares { get; set; } = [];
}
