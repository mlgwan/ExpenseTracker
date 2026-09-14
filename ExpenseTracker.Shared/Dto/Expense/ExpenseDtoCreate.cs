using ExpenseTracker.Shared.Validations;

namespace ExpenseTracker.Shared.Dto.Expense;

public record ExpenseDtoCreate(
    Guid? ItemId,
    [CurrencyAmount] decimal Cost,
    DateTime Date);
