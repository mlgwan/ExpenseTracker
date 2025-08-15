using Microsoft.AspNetCore.Components;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Frontend.Components
{
    public partial class ItemModal
    {
        // Visuals/UX
        [Parameter] public bool Visible { get; set; }
        [Parameter] public bool Saving { get; set; }
        [Parameter] public string Title { get; set; } = "Item";
        [Parameter] public string SubmitLabel { get; set; } = "Save";

        // Data
        [Parameter] public IEnumerable<ItemCategoryListDto>? ItemCategories { get; set; }
        [Parameter] public ItemFormData? InitialValues { get; set; }

        // Events
        [Parameter] public EventCallback OnCancel { get; set; }
        [Parameter] public EventCallback<ItemFormData> OnSubmit { get; set; }

        private readonly string TitleId = $"itemModalTitle_{Guid.NewGuid():N}";
        private ItemVm _vm = new();
        private bool _initializedForSession;

        protected override void OnParametersSet()
        {
            // Reinitialize every time the modal opens
            if (Visible && !_initializedForSession)
            {
                if (InitialValues is not null)
                {
                    _vm.ItemCategoryId = InitialValues.ItemCategoryId;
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
            var itemCategoryId =_vm.ItemCategoryId;

            // Normalize to UTC so parents get consistent data
            var payload = new ItemFormData(
                ItemCategoryId: itemCategoryId,
                Name: _vm.Name
            );

            await OnSubmit.InvokeAsync(payload);
        }

        private async Task OnCancelClick() => await OnCancel.InvokeAsync();

        private sealed class ItemVm
        {
            public Guid ItemCategoryId { get; set; }
            [Required]
            public string Name { get; set; }
        }
    }

    // Neutral, UI-shaped payload emitted by the modal
    public sealed record ItemFormData(Guid ItemCategoryId, string Name);

    // If your ItemListDto isn't globally available in this namespace, include or import it here.
    public sealed class ItemCategoryListDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
