namespace ExpenseTracker.Entities
{
    public class Item
    {
        public Guid ItemId { get; set; }
        public string Name { get; set; } = string.Empty;
        public required ItemCategory Category { get; set; }

    }
}
