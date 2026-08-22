using ExpenseTracker.Shared.Validations;

namespace ExpenseTracker.Shared.Dto.Expense;
public record ExpenseDtoUpdate(
    Guid Id,
    Guid? ItemId,
    [property: CurrencyAmount] decimal Cost,
    DateTime Date);