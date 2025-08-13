namespace ExpenseTracker.Shared.Dto.Expense;
public record ExpenseDtoUpdate(
    Guid Id,
    Guid? ItemId,
    decimal Cost,
    DateTime Date);