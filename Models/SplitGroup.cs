using System.ComponentModel.DataAnnotations;

namespace TcsSplitwiseGenerator.Models;

public class SplitGroup
{
    public int Id { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Purpose { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Member> Members { get; set; } = [];

    public List<Expense> Expenses { get; set; } = [];
}
