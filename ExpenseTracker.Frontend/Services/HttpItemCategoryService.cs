using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Dto.ItemCategory;
using ExpenseTracker.Shared.Services.Interfaces;
using System.Net;
using System.Net.Http.Json;

namespace ExpenseTracker.Frontend.Services
{
    // See HttpExpenseService for why this proxy exists separately from
    // ExpenseTracker.Shared.Services.ItemCategoryService (the real implementation).
    public class HttpItemCategoryService : IItemCategoryService
    {
        private readonly HttpClient _httpClient;

        public HttpItemCategoryService(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("ApiClient");
        }
        public async Task<IEnumerable<ItemCategoryDtoRead>> GetAllAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<IEnumerable<ItemCategoryDtoRead>>("ItemCategory");

            if (response != null)
            {
                return response;
            }
            else
            {
                throw new DataMisalignedException($"Model {nameof(ItemCategoryDtoRead)} did not match what the API returns in Method {nameof(GetAllAsync)}.");
            }
        }

        public async Task<ItemCategoryDtoRead?> GetByIdAsync(Guid id)
        {
            var response = await _httpClient.GetAsync($"ItemCategory/id/{id}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<ItemCategoryDtoRead>();
        }
        public async Task<ItemCategoryDtoRead?> GetByNameAsync(string name)
        {
            var response = await _httpClient.GetAsync($"ItemCategory/name/{name}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<ItemCategoryDtoRead>();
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
