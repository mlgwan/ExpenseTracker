namespace ExpenseTracker.Entities
{
    public class ExpenseEntity

    {
        public required Guid ExpenseId { get; set; }
        public ItemEntity? Item { get; set; }
        public decimal Cost { get; set; }
        public DateTime Date { get; set; }
    }
}
