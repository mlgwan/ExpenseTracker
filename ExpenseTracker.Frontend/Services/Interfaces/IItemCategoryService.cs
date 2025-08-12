using ExpenseTracker.Shared.Dto.ItemCategory;

namespace ExpenseTracker.Frontend.Services.Interfaces
{
    public interface IItemCategoryService
    {
        Task<IEnumerable<ReadItemCategoryDto>> GetAllAsync();
        Task<ReadItemCategoryDto> GetById(Guid id);
        Task CreateAsync(CreateItemCategoryDto dto);
    }
}
