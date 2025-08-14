using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Utils;
using Microsoft.AspNetCore.Components;

namespace ExpenseTracker.Frontend.Components
{
    public partial class CreateExpenseModal
    {
        [Parameter] public bool Visible { get; set; }
        [Parameter] public EventCallback OnCancel { get; set; }
        [Parameter] public EventCallback<ExpenseDtoCreate> OnSave { get; set; }
        [Parameter] public IEnumerable<ItemListDto>? Items { get; set; }
        [Parameter] public bool Saving { get; set; }

        private CreateExpenseVm _vm = new();


        protected override void OnParametersSet()
        {
            if (Visible && _vm.Date == default)
            {
                _vm.Date = DateTime.Today;
            }
        }

        private async Task HandleSubmitAsync()
        {
            var dto = new ExpenseDtoCreate(
                string.IsNullOrWhiteSpace(_vm.ItemIdString) ? null : Guid.Parse(_vm.ItemIdString),
                _vm.Cost,
                _vm.Date.ToUtcSafe()
            );

            await OnSave.InvokeAsync(dto);
        }

        private async Task OnCancelClick() => await OnCancel.InvokeAsync();

        private sealed class CreateExpenseVm
        {
            public string? ItemIdString { get; set; }
            public decimal Cost { get; set; }
            public DateTime Date { get; set; }
        }

        public sealed class ItemListDto
        {
            public Guid Id { get; set; }
            public string Name { get; set; } = string.Empty;
        }
    }
}
