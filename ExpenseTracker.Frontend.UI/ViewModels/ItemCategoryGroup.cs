using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Dto.ItemCategory;

namespace ExpenseTracker.Frontend.UI.ViewModels
{
    public class ItemCategoryGroup
    {
        public ItemCategoryDtoRead Category { get; set; } = default!;

        public List<ItemDtoRead> Items { get; set; } = [];

        public int Count => Items.Count;
    }
}
