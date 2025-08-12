using ExpenseTracker.Frontend.Services.Interfaces;
using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Dto.ItemCategory;

namespace ExpenseTracker.Frontend.Services
{
    public class ItemCategoryService : IItemCategoryService
    {
        private readonly HttpClient _httpClient;

        public ItemCategoryService(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("ApiClient");
        }
        public async Task<IEnumerable<ItemCategoryDtoRead>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<ItemCategoryDtoRead>>("ItemCategory");
        }

        public async Task<ItemCategoryDtoRead> GetById(Guid id)
        {
            return await _httpClient.GetFromJsonAsync<ItemCategoryDtoRead>($"ItemCategory/{id}");
        }

        public async Task CreateAsync(ItemCategoryDtoCreate dto)
        {
            await _httpClient.PostAsJsonAsync("ItemCategory", dto);
        }
    }
}
