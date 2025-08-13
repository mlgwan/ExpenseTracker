namespace ExpenseTracker.Shared.Dto.Item;

public record ItemDtoCreate(
    string Name, 
    Guid ItemCategoryId);
