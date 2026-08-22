using ExpenseTracker.Frontend.UI.ViewModels;
using ExpenseTracker.Shared.Dto.Expense;
using Microsoft.AspNetCore.Components;

namespace ExpenseTracker.Frontend.UI.Components.Accordions
{
    public partial class ExpenseDayAccordion
    {
        [Parameter]
        public ExpenseDayGroup DayGroup { get; set; } = default!;

        [Parameter]
        public EventCallback<ExpenseDtoRead> OnEditExpense { get; set; }

        [Parameter]
        public EventCallback<Guid> OnDeleteExpense { get; set; }

        private string Key => DayGroup.Day.ToString("yyyyMMdd");

        private string AccordionId => $"day-accordion-{Key}";
        private string CollapseId => $"day-collapse-{Key}";
    }
}
