using ExpenseTracker.Frontend.UI.ViewModels;
using ExpenseTracker.Shared.Dto.Expense;
using Microsoft.AspNetCore.Components;

namespace ExpenseTracker.Frontend.UI.Components.Accordions
{
    public partial class ExpenseYearAccordion
    {
        [Parameter]
        public ExpenseYearGroup YearGroup { get; set; } = default!;

        [Parameter]
        public EventCallback<ExpenseDtoRead> OnEditExpense { get; set; }

        [Parameter]
        public EventCallback<Guid> OnDeleteExpense { get; set; }

        private string Key => YearGroup.Year.ToString("yyyy");

        private string AccordionId => $"year-accordion-{Key}";
        private string CollapseId => $"year-collapse-{Key}";
    }
}
