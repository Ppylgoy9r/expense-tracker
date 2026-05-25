namespace TcsSplitwiseGenerator.Models;

public class ExpenseShare
{
    public int Id { get; set; }

    public int ExpenseId { get; set; }

    public Expense? Expense { get; set; }

    public int MemberId { get; set; }

    public Member? Member { get; set; }

    public decimal AmountOwed { get; set; }
}
