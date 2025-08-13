namespace ExpenseTracker.Shared.Dto.Item;

public record ItemDtoUpdate(
    Guid Id,
    string Name, 
    Guid ItemCategoryId);
