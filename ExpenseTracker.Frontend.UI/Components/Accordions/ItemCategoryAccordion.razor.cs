using ExpenseTracker.Frontend.UI.ViewModels;
using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Dto.ItemCategory;
using Microsoft.AspNetCore.Components;

namespace ExpenseTracker.Frontend.UI.Components.Accordions
{
    public partial class ItemCategoryAccordion
    {
        [Parameter]
        public ItemCategoryGroup CategoryGroup { get; set; } = default!;

        [Parameter]
        public EventCallback<ItemDtoRead> OnEditItem { get; set; }

        [Parameter]
        public EventCallback<Guid> OnDeleteItem { get; set; }

        [Parameter]
        public EventCallback<ItemCategoryDtoRead> OnEditCategory { get; set; }

        [Parameter]
        public EventCallback<Guid> OnDeleteCategory { get; set; }

        [Parameter]
        public EventCallback<Guid> OnCreateItem { get; set; }

        private string CollapseId =>
            $"category-{CategoryGroup.Category.Id}";
    }
}
