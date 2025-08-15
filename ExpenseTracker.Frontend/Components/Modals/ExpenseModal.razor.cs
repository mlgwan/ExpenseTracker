using Microsoft.AspNetCore.Components;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Frontend.Components
{
    public partial class ExpenseModal
    {
        // Visuals/UX
        [Parameter] public bool Visible { get; set; }
        [Parameter] public bool Saving { get; set; }
        [Parameter] public string Title { get; set; } = "Expense";
        [Parameter] public string SubmitLabel { get; set; } = "Save";

        // Data
        [Parameter] public IEnumerable<ItemListDto>? Items { get; set; }
        [Parameter] public ExpenseFormData? InitialValues { get; set; }

        // Events
        [Parameter] public EventCallback OnCancel { get; set; }
        [Parameter] public EventCallback<ExpenseFormData> OnSubmit { get; set; }

        private readonly string TitleId = $"expenseModalTitle_{Guid.NewGuid():N}";
        private ExpenseVm _vm = new();
        private bool _initializedForSession;

        protected override void OnParametersSet()
        {
            // Reinitialize every time the modal opens
            if (Visible && !_initializedForSession)
            {
                if (InitialValues is not null)
                {
                    _vm.ItemIdString = InitialValues.ItemId?.ToString();
                    _vm.Cost = InitialValues.Cost;
                    // Keep the date field in local time for editing; convert to UTC on submit
                    _vm.Date = InitialValues.DateUtc.ToLocalTime();
                }
                else
                {
                    // Default date on first open for create flow
                    _vm = new ExpenseVm { Date = DateTime.Today };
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
            var itemId = string.IsNullOrWhiteSpace(_vm.ItemIdString)
                ? (Guid?)null
                : Guid.Parse(_vm.ItemIdString);

            // Normalize to UTC so parents get consistent data
            var payload = new ExpenseFormData(
                ItemId: itemId,
                Cost: _vm.Cost,
                DateUtc: _vm.Date.ToUniversalTime()
            );

            await OnSubmit.InvokeAsync(payload);
        }

        private async Task OnCancelClick() => await OnCancel.InvokeAsync();

        private sealed class ExpenseVm
        {
            public string? ItemIdString { get; set; }
            [CurrencyAmount]
            public decimal Cost { get; set; } = 0.01m;
            public DateTime Date { get; set; }
        }
    }

    // Neutral, UI-shaped payload emitted by the modal
    public sealed record ExpenseFormData(Guid? ItemId, decimal Cost, DateTime DateUtc);

    // If your ItemListDto isn't globally available in this namespace, include or import it here.
    public sealed class ItemListDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
