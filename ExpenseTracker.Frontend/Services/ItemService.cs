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
        public async Task<IEnumerable<ItemDtoRead>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<ItemDtoRead>>("Item");
        }

        public async Task<ItemDtoRead> GetById(Guid id)
        {
            return await _httpClient.GetFromJsonAsync<ItemDtoRead>($"Item/{id}");
        }

        public async Task<IEnumerable<ItemDtoRead>> GetByCategoryIdAsync(Guid categoryId)
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<ItemDtoRead>>($"Item/categoryId:{categoryId}");
        }

        public async Task CreateAsync(ItemDtoCreate dto)
        {
            await _httpClient.PostAsJsonAsync("Item", dto);
        }
    }
}
