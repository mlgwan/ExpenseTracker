using ExpenseTracker.Shared.Dto.Expense;

namespace ExpenseTracker.Frontend.UI.ViewModels
{
    public class ExpenseDayGroup
    {
        public DateOnly Day { get; set; }
        public List<ExpenseDtoRead> Expenses { get; set; } = [];

        public decimal Total => Expenses.Sum(e => e.Cost);
        public int Count => Expenses.Count;
    }
}
