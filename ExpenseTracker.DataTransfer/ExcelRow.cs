namespace ExpenseTracker.DataTransfer
{
    internal class ExcelRow
    {
        public DateTime date { get; set; }

        public List<ExcelExpense> ExcelExpenses { get; set; } = [];


        public void AddNewExcelExpense(decimal cost, string item, string category)
        {
            var newExcelExpense = new ExcelExpense() { Category = category, Cost = cost, Item = item };
            ExcelExpenses.Add(newExcelExpense);
        }
    }
}
