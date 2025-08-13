namespace ExpenseTracker.Shared.Dto.Expense;

public record ExpenseDtoCreate(
    Guid? ItemId, 
    decimal Cost, 
    DateTime Date);
