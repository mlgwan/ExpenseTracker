using ExpenseTracker.Frontend.UI.Components.Modals;
using Microsoft.AspNetCore.Components;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Frontend.UI.Components
{
    public partial class ItemCategoryModal : ModalComponentBase
    {
        [Parameter]
        public ItemCategoryFormData? InitialValues { get; set; }

        [Parameter]
        public EventCallback<ItemCategoryFormData> OnSubmit { get; set; }

        private ItemCategoryVm _vm = new();

        protected override void Initialize()
        {
            _vm = InitialValues is null
                ? new ItemCategoryVm()
                : new ItemCategoryVm
                {
                    Name = InitialValues.Name
                };
        }

        private Task HandleSubmitAsync()
            => OnSubmit.InvokeAsync(new ItemCategoryFormData(
                _vm.Name));

        private sealed class ItemCategoryVm
        {
            [Required]
            public string Name { get; set; } = string.Empty;
        }
    }
    public sealed record ItemCategoryFormData(string Name);

}
