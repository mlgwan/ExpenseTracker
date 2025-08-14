using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Dto.ItemCategory;
using Microsoft.AspNetCore.Components;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Frontend.Components
{
    public partial class CreateItemCategoryModal
    {
        // Parameters
        [Parameter] public bool Visible { get; set; }
        [Parameter] public EventCallback OnCancel { get; set; }
        [Parameter] public EventCallback<ItemCategoryDtoCreate> OnSave { get; set; }
        [Parameter] public bool Saving { get; set; }

        // Local form state
        private CreateItemCategoryVm _vm = new();

        private async Task HandleSubmitAsync()
        {
            var dto = new ItemCategoryDtoCreate(
                _vm.Name
            );

            await OnSave.InvokeAsync(dto);
        }

        private async Task OnCancelClick() => await OnCancel.InvokeAsync();

        // View model: string for ItemId so empty option binds naturally
        private sealed class CreateItemCategoryVm
        {
            [Required(AllowEmptyStrings = false)]
            public string Name { get; set; } = string.Empty;
        }
    }
}
