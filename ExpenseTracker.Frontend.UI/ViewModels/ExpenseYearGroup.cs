namespace ExpenseTracker.Frontend.UI.ViewModels
{
    public class ExpenseYearGroup
    {
        public int Year { get; set; }
        public List<ExpenseMonthGroup> Months { get; set; } = [];

        public decimal Total => Months.Sum(m => m.Total);
        public int Count => Months.Sum(m => m.Count);
    }
}
