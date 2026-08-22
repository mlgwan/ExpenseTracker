using ExpenseTracker.Frontend.UI.ViewModels;
using ExpenseTracker.Shared.Dto.Expense;
using Microsoft.AspNetCore.Components;

namespace ExpenseTracker.Frontend.UI.Components.Accordions
{
    public partial class ExpenseMonthAccordion
    {
        [Parameter]
        public ExpenseMonthGroup MonthGroup { get; set; } = default!;

        [Parameter]
        public EventCallback<ExpenseDtoRead> OnEditExpense { get; set; }

        [Parameter]
        public EventCallback<Guid> OnDeleteExpense { get; set; }

        private string Key => MonthGroup.Month.ToString("yyyyMM");

        private string AccordionId => $"month-accordion-{Key}";
        private string CollapseId => $"month-collapse-{Key}";
    }
}
