namespace ExpenseTracker.Entities
{
    public class Expense
    {
        public Guid ExpenseId { get; set; }
        public Item? Item { get; set; }
        public decimal Cost { get; set; }
        public DateTime Date { get; set; }
    }
}
