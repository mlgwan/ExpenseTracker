using ExpenseTracker.Frontend.UI.Components.Modals;
using Microsoft.AspNetCore.Components;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Frontend.UI.Components
{
    public partial class ItemModal : ModalComponentBase
    {
        [Parameter]
        public IEnumerable<ItemCategoryListDto>? ItemCategories { get; set; }

        [Parameter]
        public ItemFormData? InitialValues { get; set; }

        [Parameter]
        public EventCallback<ItemFormData> OnSubmit { get; set; }

        private ItemVm _vm = new();

        protected override void Initialize()
        {
            _vm = InitialValues is null
                ? new ItemVm()
                : new ItemVm
                {
                    ItemCategoryId = InitialValues.ItemCategoryId,
                    Name = InitialValues.Name
                };
        }

        private Task HandleSubmitAsync()
            => OnSubmit.InvokeAsync(new ItemFormData(
                _vm.ItemCategoryId,
                _vm.Name));

        private sealed class ItemVm
        {
            public Guid ItemCategoryId { get; set; }

            [Required]
            public string Name { get; set; } = string.Empty;
        }
    }
    public sealed record ItemFormData(Guid ItemCategoryId, string Name);

    public sealed class ItemCategoryListDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
