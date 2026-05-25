using TcsSplitwiseGenerator.Models;
using TcsSplitwiseGenerator.ViewModels;

namespace TcsSplitwiseGenerator.Services;

public class SettlementService
{
    public List<MemberBalance> CalculateBalances(SplitGroup group)
    {
        return group.Members
            .OrderBy(member => member.Name)
            .Select(member =>
            {
                var paid = group.Expenses
                    .Where(expense => expense.PaidByMemberId == member.Id)
                    .Sum(expense => expense.Amount);

                var owes = group.Expenses
                    .SelectMany(expense => expense.Shares)
                    .Where(share => share.MemberId == member.Id)
                    .Sum(share => share.AmountOwed);

                return new MemberBalance(member.Id, member.Name, paid, owes, paid - owes);
            })
            .ToList();
    }

    public List<SettlementTransfer> BuildSettlementPlan(IEnumerable<MemberBalance> balances)
    {
        var debtors = balances
            .Where(balance => balance.Net < 0)
            .Select(balance => new RunningBalance(balance.Name, Math.Abs(balance.Net)))
            .OrderByDescending(balance => balance.Amount)
            .ToList();

        var creditors = balances
            .Where(balance => balance.Net > 0)
            .Select(balance => new RunningBalance(balance.Name, balance.Net))
            .OrderByDescending(balance => balance.Amount)
            .ToList();

        var plan = new List<SettlementTransfer>();
        var debtorIndex = 0;
        var creditorIndex = 0;

        while (debtorIndex < debtors.Count && creditorIndex < creditors.Count)
        {
            var debtor = debtors[debtorIndex];
            var creditor = creditors[creditorIndex];
            var amount = Math.Min(debtor.Amount, creditor.Amount);

            if (amount > 0)
            {
                plan.Add(new SettlementTransfer(debtor.Name, creditor.Name, Math.Round(amount, 2)));
            }

            debtor.Amount -= amount;
            creditor.Amount -= amount;

            if (debtor.Amount <= 0.01m)
            {
                debtorIndex++;
            }

            if (creditor.Amount <= 0.01m)
            {
                creditorIndex++;
            }
        }

        return plan;
    }

    private sealed class RunningBalance(string name, decimal amount)
    {
        public string Name { get; } = name;

        public decimal Amount { get; set; } = amount;
    }
}
