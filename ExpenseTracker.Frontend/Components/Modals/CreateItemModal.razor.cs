using ExpenseTracker.Shared.Dto.Item;
using Microsoft.AspNetCore.Components;

namespace ExpenseTracker.Frontend.Components
{
    public partial class CreateItemModal
    {
        [Parameter] public bool Visible { get; set; }
        [Parameter] public EventCallback OnCancel { get; set; }
        [Parameter] public EventCallback<ItemDtoCreate> OnSave { get; set; }
        [Parameter] public IEnumerable<ItemCategoryListDto>? ItemCategories { get; set; }
        [Parameter] public bool Saving { get; set; }

        private CreateItemVm _vm = new();

        private async Task HandleSubmitAsync()
        {
            var dto = new ItemDtoCreate(
                _vm.Name,
               _vm.ItemCategoryIdString
            );

            await OnSave.InvokeAsync(dto);
        }

        private async Task OnCancelClick() => await OnCancel.InvokeAsync();

        private sealed class CreateItemVm
        {
            public Guid ItemCategoryIdString { get; set; }
            public string Name { get; set; } = string.Empty;
        }

        public sealed class ItemCategoryListDto
        {
            public Guid Id { get; set; }
            public string Name { get; set; } = string.Empty;
        }
    }
}
