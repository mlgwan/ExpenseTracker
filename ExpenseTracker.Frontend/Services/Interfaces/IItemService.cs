using ExpenseTracker.Shared.Dto.Item;

namespace ExpenseTracker.Frontend.Services.Interfaces
{
    public interface IItemService
    {
        Task<IEnumerable<ReadItemDto>> GetAllAsync();
        Task<ReadItemDto> GetById(Guid id);
        Task CreateAsync(CreateItemDto dto);
    }
}
