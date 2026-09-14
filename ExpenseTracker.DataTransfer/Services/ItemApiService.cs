using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.DataTransfer.Services
{
    public class ItemApiService : IItemService
    {
        private readonly HttpClient _client;

        public ItemApiService(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("ApiClient");
        }

        public async Task<IEnumerable<ItemDtoRead>> GetAllAsync()
        {
            return await _client.GetFromJsonAsync<List<ItemDtoRead>>("Item") ?? [];
        }

        public async Task<ItemDtoRead> GetByIdAsync(Guid id)
        {
            var result = await _client.GetFromJsonAsync<ItemDtoRead>($"Item/{id}");

            return result ?? throw new KeyNotFoundException(
                $"Item with Id: {id} not found.");
        }

        public async Task<IEnumerable<ItemDtoRead>> GetByCategoryIdAsync(Guid categoryId)
        {
            return await _client.GetFromJsonAsync<List<ItemDtoRead>>(
                $"Item/categoryId:{categoryId}") ?? [];
        }

        public async Task<Guid> CreateAsync(ItemDtoCreate dto)
        {
            var response = await _client.PostAsJsonAsync("Item", dto);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<Guid>();
        }

        public async Task UpdateAsync(ItemDtoUpdate dto)
        {
            var response = await _client.PutAsJsonAsync("Item", dto);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(Guid id)
        {
            var response = await _client.DeleteAsync($"Item/{id}");
            response.EnsureSuccessStatusCode();
        }
    }

}
