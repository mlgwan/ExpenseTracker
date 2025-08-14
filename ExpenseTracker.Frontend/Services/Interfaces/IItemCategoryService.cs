using ExpenseTracker.Shared.Dto.ItemCategory;

namespace ExpenseTracker.Frontend.Services.Interfaces
{
    public interface IItemCategoryService
    {
        Task<IEnumerable<ItemCategoryDtoRead>> GetAllAsync();
        Task<ItemCategoryDtoRead> GetById(Guid id);
        Task CreateAsync(ItemCategoryDtoCreate dto);
        Task UpdateAsync(ItemCategoryDtoUpdate dto);

        Task DeleteAsync(Guid id);
    }
}
