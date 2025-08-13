namespace ExpenseTracker.Shared.Dto.Item
{
    public record ItemDtoRead(
        Guid Id,
        string Name,
        Guid ItemCategoryId,
        string ItemCategoryName);
}
