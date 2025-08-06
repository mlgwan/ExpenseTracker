namespace ExpenseTracker.Entities
{
    public class ItemCategory
    {
        public ItemCategory()
        {
            Items = new List<Item>();
        }
        public Guid ItemCategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public IList<Item> Items { get; set; }
    }
}
