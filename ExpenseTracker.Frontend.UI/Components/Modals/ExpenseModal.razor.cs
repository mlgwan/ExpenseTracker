using ExpenseTracker.Frontend.UI.Components.Modals;
using ExpenseTracker.Shared.Validations;
using Microsoft.AspNetCore.Components;

namespace ExpenseTracker.Frontend.UI.Components
{
    public partial class ExpenseModal : ModalComponentBase
    {
        [Parameter]
        public IEnumerable<ItemListDto>? Items { get; set; }

        [Parameter]
        public ExpenseFormData? InitialValues { get; set; }

        [Parameter]
        public EventCallback<ExpenseFormData> OnSubmit { get; set; }

        private ExpenseVm _vm = new();

        protected override void Initialize()
        {
            if (InitialValues is null)
            {
                _vm = new ExpenseVm
                {
                    Date = DateTime.Today,
                    Cost = 0.01m
                };

                return;
            }

            _vm = new ExpenseVm
            {
                ItemIdString = InitialValues.ItemId?.ToString(),
                Cost = InitialValues.Cost,
                Date = InitialValues.DateUtc.ToLocalTime()
            };
        }

        private Task HandleSubmitAsync()
        {
            Guid? itemId = string.IsNullOrWhiteSpace(_vm.ItemIdString)
                ? null
                : Guid.Parse(_vm.ItemIdString);

            return OnSubmit.InvokeAsync(new ExpenseFormData(
                itemId,
                _vm.Cost,
                _vm.Date.ToUniversalTime()));
        }

        private sealed class ExpenseVm
        {
            public string? ItemIdString { get; set; }

            [CurrencyAmount]
            public decimal Cost { get; set; } = 0.01m;

            public DateTime Date { get; set; }
        }
    }
    public sealed record ExpenseFormData(Guid? ItemId, decimal Cost, DateTime DateUtc);
    public sealed class ItemListDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
