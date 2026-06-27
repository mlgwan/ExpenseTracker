namespace ExpenseTracker.DataTransfer
{
    internal class ExcelExpense
    {
        public string Category { get; set; } = string.Empty;
        public string Item { get; set; } = string.Empty;
        public decimal Cost { get; set; }
    }
}
