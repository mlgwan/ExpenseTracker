namespace ExpenseTracker.Frontend.UI.ViewModels
{
    public class ExpenseMonthGroup
    {
        public DateTime Month { get; set; }
        public List<ExpenseDayGroup> Days { get; set; } = [];

        public decimal Total => Days.Sum(d => d.Total);
        public int Count => Days.Sum(d => d.Count);
    }
}
