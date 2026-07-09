using ExpenseTracker.Frontend.Services.Interfaces;
using ExpenseTracker.Shared.Dto.Item;
using System.Net.Http.Json;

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
