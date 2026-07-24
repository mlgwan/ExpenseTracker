using ExpenseTracker.Shared.Dto.Item;

namespace ExpenseTracker.Shared.Services.Interfaces
{
    public interface IItemService
    {
        Task<IEnumerable<ItemDtoRead>> GetAllAsync();
        Task<ItemDtoRead> GetByIdAsync(Guid id);
        Task<IEnumerable<ItemDtoRead>> GetByCategoryIdAsync(Guid categoryId);
        Task<Guid> CreateAsync(ItemDtoCreate dto);
        Task UpdateAsync(ItemDtoUpdate dto);

        Task DeleteAsync(Guid id);
    }
}
