using ExpenseTracker.Frontend.Services.Interfaces;
using ExpenseTracker.Shared.Dto.ItemCategory;
using System.Net.Http.Json;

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
            var resp = await _httpClient.PostAsJsonAsync("ItemCategory", dto);

            if (!resp.IsSuccessStatusCode)
            {
                var body = await resp.Content.ReadAsStringAsync();
                throw new HttpRequestException(
                    $"Create ItemCategory failed: {(int)resp.StatusCode} {resp.ReasonPhrase}. Body: {body}");
            }
        }
        public async Task UpdateAsync(ItemCategoryDtoUpdate dto)
        {
            var resp = await _httpClient.PutAsJsonAsync("ItemCategory", dto);

            if (!resp.IsSuccessStatusCode)
            {
                var body = await resp.Content.ReadAsStringAsync();
                throw new HttpRequestException(
                    $"Update ItemCategory failed: {(int)resp.StatusCode} {resp.ReasonPhrase}. Body: {body}");
            }
        }
        public async Task DeleteAsync(Guid id)
        {
            var resp = await _httpClient.DeleteAsync($"ItemCategory/{id}");

            if (!resp.IsSuccessStatusCode)
            {
                var body = await resp.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Delete Item Category with id: {id} failed: {(int)resp.StatusCode} {resp.ReasonPhrase}. Body: {body}");
            }
        }


    }
}
