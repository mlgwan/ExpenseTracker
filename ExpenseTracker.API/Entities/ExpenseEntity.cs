namespace ExpenseTracker.Entities
{
    public class ExpenseEntity

    {
        public Guid Id { get; set; }

        public Guid? ItemId { get; set; }
        public ItemEntity? Item { get; set; }
        public decimal Cost { get; set; }
        public DateTime Date { get; set; }
    }

    public record CreateExpenseDTO (Guid? ItemId, decimal Cost, DateTime Date);
}
