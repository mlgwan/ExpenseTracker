namespace ExpenseTracker.Shared.Dto.Expense;

public record ExpenseDtoRead(
    Guid Id,
    Guid? ItemId,
    decimal Cost,
    DateTime Date,
    string? ItemName);