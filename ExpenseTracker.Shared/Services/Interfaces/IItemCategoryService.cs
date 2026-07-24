using ExpenseTracker.Shared.Dto.ItemCategory;

namespace ExpenseTracker.Shared.Services.Interfaces
{
    public interface IItemCategoryService
    {
        Task<IEnumerable<ItemCategoryDtoRead>> GetAllAsync();
        Task<ItemCategoryDtoRead?> GetByIdAsync(Guid id);

        Task<ItemCategoryDtoRead?> GetByNameAsync(string name);
        Task CreateAsync(ItemCategoryDtoCreate dto);
        Task UpdateAsync(ItemCategoryDtoUpdate dto);

        Task DeleteAsync(Guid id);
    }
}
