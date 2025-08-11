namespace ExpenseTracker.Entities
{
    public class ItemCategoryEntity
    {
        public ItemCategoryEntity()
        {
            Items = new List<ItemEntity>();
        }
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<ItemEntity> Items { get; set; } = new List<ItemEntity>();
    }

    public record CreateItemCategoryDTO(string Name);
}
