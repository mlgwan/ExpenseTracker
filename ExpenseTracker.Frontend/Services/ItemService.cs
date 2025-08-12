using ExpenseTracker.Frontend.Services.Interfaces;
using ExpenseTracker.Shared.Dto.Item;

namespace ExpenseTracker.Frontend.Services
{
    public class ItemService : IItemService
    {
        private readonly HttpClient _httpClient;

        public ItemService(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("ApiClient");
        }
        public async Task<IEnumerable<ReadItemDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<ReadItemDto>>("Item");
        }

        public async Task<ReadItemDto> GetById(Guid id)
        {
            return await _httpClient.GetFromJsonAsync<ReadItemDto>($"Item/{id}");
        }

        public async Task<IEnumerable<ReadItemDto>> GetByCategoryIdAsync(Guid categoryId)
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<ReadItemDto>>($"Item/categoryId:{categoryId}");
        }

        public async Task CreateAsync(CreateItemDto dto)
        {
            await _httpClient.PostAsJsonAsync("Item", dto);
        }
    }
}
