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
        public async Task<IEnumerable<ReadItemCategoryDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<ReadItemCategoryDto>>("ItemCategory");
        }

        public async Task<ReadItemCategoryDto> GetById(Guid id)
        {
            return await _httpClient.GetFromJsonAsync<ReadItemCategoryDto>($"ItemCategory/{id}");
        }

        public async Task CreateAsync(CreateItemCategoryDto dto)
        {
            await _httpClient.PostAsJsonAsync("ItemCategory", dto);
        }
    }
}
