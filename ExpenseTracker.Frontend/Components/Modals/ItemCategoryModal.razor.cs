using Microsoft.AspNetCore.Components;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Frontend.Components
{
    public partial class ItemCategoryModal
    {
        // Visuals/UX
        [Parameter] public bool Visible { get; set; }
        [Parameter] public bool Saving { get; set; }
        [Parameter] public string Title { get; set; } = "ItemCategory";
        [Parameter] public string SubmitLabel { get; set; } = "Save";

        // Data
        [Parameter] public ItemCategoryFormData? InitialValues { get; set; }

        // Events
        [Parameter] public EventCallback OnCancel { get; set; }
        [Parameter] public EventCallback<ItemCategoryFormData> OnSubmit { get; set; }

        private readonly string TitleId = $"itemCategoryModalTitle_{Guid.NewGuid():N}";
        private ItemCategoryVm _vm = new();
        private bool _initializedForSession;

        protected override void OnParametersSet()
        {
            // Reinitialize every time the modal opens
            if (Visible && !_initializedForSession)
            {
                if (InitialValues is not null)
                {
                    _vm.Name = InitialValues.Name;
                }
                _initializedForSession = true;
            }

            // When closing, allow re-init on next open
            if (!Visible && _initializedForSession)
            {
                _initializedForSession = false;
            }
        }

        private async Task HandleSubmitAsync()
        {

            var payload = new ItemCategoryFormData(
                Name: _vm.Name
            );

            await OnSubmit.InvokeAsync(payload);
        }

        private async Task OnCancelClick() => await OnCancel.InvokeAsync();

        private sealed class ItemCategoryVm
        {
            [Required]
            public string Name { get; set; }
        }
    }

    // Neutral, UI-shaped payload emitted by the modal
    public sealed record ItemCategoryFormData(string Name);

}
