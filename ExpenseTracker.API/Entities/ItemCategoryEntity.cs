namespace ExpenseTracker.Entities
{
    public class ItemCategoryEntity
    {
        public ItemCategoryEntity()
        {
            Items = new List<ItemEntity>();
        }
        public required Guid ItemCategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public IList<ItemEntity> Items { get; set; }
    }
}
