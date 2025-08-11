namespace ExpenseTracker.Entities
{
    public class ItemEntity
    {
        public required Guid ItemId { get; set; }
        public string Name { get; set; } = string.Empty;
        public required ItemCategoryEntity Category { get; set; }

    }
}
