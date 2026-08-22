using ExpenseTracker.Shared.Services.Interfaces;
using ExpenseTracker.Shared.Dto.Item;
using System.Net.Http.Json;

namespace ExpenseTracker.Frontend.Services
{
    // See HttpExpenseService for why this proxy exists separately from
    // ExpenseTracker.Shared.Services.ItemService (the real implementation).
    public class HttpItemService : IItemService
    {
        private readonly HttpClient _httpClient;

        public HttpItemService(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("ApiClient");
        }
        public async Task<IEnumerable<ItemDtoRead>> GetAllAsync()
        {
            var response = await _httpClient.GetFromJsonAsync<IEnumerable<ItemDtoRead>>("Item");

            if (response != null)
            {
                return response;
            }
            else
            {
                throw new DataMisalignedException($"Model {nameof(ItemDtoRead)} did not match what the API returns in Method {nameof(GetAllAsync)}.");
            }
        }

        public async Task<ItemDtoRead> GetByIdAsync(Guid id)
        {
            var response = await _httpClient.GetFromJsonAsync<ItemDtoRead>($"Item/{id}");

            if (response != null)
            {
                return response;
            }
            else
            {
                throw new DataMisalignedException($"Model {nameof(ItemDtoRead)} did not match what the API returns in Method {nameof(GetByIdAsync)}.");
            }
        }

        public async Task<IEnumerable<ItemDtoRead>> GetByCategoryIdAsync(Guid categoryId)
        {
            var response = await _httpClient.GetFromJsonAsync<IEnumerable<ItemDtoRead>>($"Item/categoryId:{categoryId}");
            if (response != null)
            {
                return response;
            }
            else
            {
                throw new DataMisalignedException($"Model {nameof(ItemDtoRead)} did not match what the API returns in Method {nameof(GetByCategoryIdAsync)}.");
            }
        }

        public async Task<Guid> CreateAsync(ItemDtoCreate dto)
        {
            var resp = await _httpClient.PostAsJsonAsync("Item", dto);

            if (!resp.IsSuccessStatusCode)
            {
                var body = await resp.Content.ReadAsStringAsync();
                throw new HttpRequestException(
                    $"Create Item failed: {(int)resp.StatusCode} {resp.ReasonPhrase}. Body: {body}");
            }

            var createdItem =
                await resp.Content.ReadFromJsonAsync<ItemDtoRead>();

            if (createdItem == null)
            {
                throw new DataMisalignedException($"Model {nameof(ItemDtoRead)} did not match what the API returns.");
            }

            return createdItem.Id;
        }
        public async Task UpdateAsync(ItemDtoUpdate dto)
        {
            var resp = await _httpClient.PutAsJsonAsync("Item", dto);

            if (!resp.IsSuccessStatusCode)
            {
                var body = await resp.Content.ReadAsStringAsync();
                throw new HttpRequestException(
                    $"Update Item failed: {(int)resp.StatusCode} {resp.ReasonPhrase}. Body: {body}");
            }
        }
        public async Task DeleteAsync(Guid id)
        {
            var resp = await _httpClient.DeleteAsync($"Item/{id}");

            if (!resp.IsSuccessStatusCode)
            {
                var body = await resp.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Delete item with id: {id} failed: {(int)resp.StatusCode} {resp.ReasonPhrase}. Body: {body}");
            }
        }


    }
}
