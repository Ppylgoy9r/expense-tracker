using Microsoft.EntityFrameworkCore;
using TcsSplitwiseGenerator.Models;

namespace TcsSplitwiseGenerator.Data;

public class SplitwiseDbContext(DbContextOptions<SplitwiseDbContext> options) : DbContext(options)
{
    public DbSet<SplitGroup> Groups => Set<SplitGroup>();

    public DbSet<Member> Members => Set<Member>();

    public DbSet<Expense> Expenses => Set<Expense>();

    public DbSet<ExpenseShare> ExpenseShares => Set<ExpenseShare>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Expense>()
            .Property(expense => expense.Amount)
            .HasPrecision(12, 2);

        modelBuilder.Entity<ExpenseShare>()
            .Property(share => share.AmountOwed)
            .HasPrecision(12, 2);

        modelBuilder.Entity<SplitGroup>()
            .HasMany(group => group.Members)
            .WithOne(member => member.SplitGroup)
            .HasForeignKey(member => member.SplitGroupId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SplitGroup>()
            .HasMany(group => group.Expenses)
            .WithOne(expense => expense.SplitGroup)
            .HasForeignKey(expense => expense.SplitGroupId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Expense>()
            .HasMany(expense => expense.Shares)
            .WithOne(share => share.Expense)
            .HasForeignKey(share => share.ExpenseId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Expense>()
            .HasOne(expense => expense.PaidByMember)
            .WithMany(member => member.PaidExpenses)
            .HasForeignKey(expense => expense.PaidByMemberId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
