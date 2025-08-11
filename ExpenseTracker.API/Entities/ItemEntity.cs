namespace ExpenseTracker.Entities
{
    public class ItemEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public Guid ItemCategoryId { get; set; }
        public ItemCategoryEntity ItemCategory { get; set; }

    }

    public record CreateItemDTO(string Name, Guid ItemCategoryId);
}
