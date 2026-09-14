using ExpenseTracker.Shared.Dto.ItemCategory;
using ExpenseTracker.Shared.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.DataTransfer.Services
{
    public class ItemCategoryApiService : IItemCategoryService
    {
        private readonly HttpClient _client;

        public ItemCategoryApiService(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("ApiClient");
        }

        public async Task<IEnumerable<ItemCategoryDtoRead>> GetAllAsync()
        {
            return await _client.GetFromJsonAsync<List<ItemCategoryDtoRead>>(
                       "ItemCategory")
                   ?? [];
        }

        public async Task<ItemCategoryDtoRead?> GetByIdAsync(Guid id)
        {
            return await _client.GetFromJsonAsync<ItemCategoryDtoRead>(
                $"ItemCategory/id/{id}");
        }

        public async Task<ItemCategoryDtoRead?> GetByNameAsync(string name)
        {
            return await _client.GetFromJsonAsync<ItemCategoryDtoRead>(
                $"ItemCategory/name/{Uri.EscapeDataString(name)}");
        }

        public async Task CreateAsync(ItemCategoryDtoCreate dto)
        {
            var response = await _client.PostAsJsonAsync("ItemCategory", dto);
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateAsync(ItemCategoryDtoUpdate dto)
        {
            var response = await _client.PutAsJsonAsync("ItemCategory", dto);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(Guid id)
        {
            var response = await _client.DeleteAsync($"ItemCategory/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
