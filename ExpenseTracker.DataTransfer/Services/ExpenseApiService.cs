using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.DataTransfer.Services
{

    public class ExpenseApiService : IExpenseService
    {
        private readonly HttpClient _client;

        public ExpenseApiService(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient("ApiClient");
        }

        public async Task<IEnumerable<ExpenseDtoRead>> GetAllAsync()
        {
            return await _client.GetFromJsonAsync<List<ExpenseDtoRead>>("Expense")
                   ?? [];
        }

        public async Task<ExpenseDtoRead> GetByIdAsync(Guid id)
        {
            var result = await _client.GetFromJsonAsync<ExpenseDtoRead>(
                $"Expense/{id}");

            return result
                   ?? throw new KeyNotFoundException(
                       $"Expense with Id: {id} not found.");
        }

        public async Task CreateAsync(ExpenseDtoCreate dto)
        {
            var response = await _client.PostAsJsonAsync("Expense", dto);
            response.EnsureSuccessStatusCode();
        }

        public async Task CreateInBulkAsync(List<ExpenseDtoCreate> dtos)
        {
            var response = await _client.PostAsJsonAsync("Expense/bulk", dtos);
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateAsync(ExpenseDtoUpdate dto)
        {
            var response = await _client.PutAsJsonAsync("Expense", dto);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(Guid id)
        {
            var response = await _client.DeleteAsync($"Expense/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
