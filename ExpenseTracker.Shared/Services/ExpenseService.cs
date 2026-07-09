using ExpenseTracker.Frontend.Services.Interfaces;
using ExpenseTracker.Shared.Dto.Expense;
using System.Net.Http.Json;

namespace ExpenseTracker.Frontend.Services;

public class ExpenseService : IExpenseService
{
    private readonly HttpClient _httpClient;

    public ExpenseService(IHttpClientFactory factory)
    {
        _httpClient = factory.CreateClient("ApiClient");
    }

    public async Task<IEnumerable<ExpenseDtoRead>> GetAllAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<ExpenseDtoRead>>("Expense");
    }

    public async Task<ExpenseDtoRead> GetById(Guid id)
    {
        return await _httpClient.GetFromJsonAsync<ExpenseDtoRead>($"Expense/{id}");
    }

    public async Task CreateAsync(ExpenseDtoCreate dto)
    {
        var resp = await _httpClient.PostAsJsonAsync("Expense", dto);

        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync();
            throw new HttpRequestException(
                $"Create expense failed: {(int)resp.StatusCode} {resp.ReasonPhrase}. Body: {body}");
        }

    }

    public async Task CreateInBulkAsync(List<ExpenseDtoCreate> dtos)
    {
        var resp = await _httpClient.PostAsJsonAsync("Expense/bulk", dtos);

        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync();
            throw new HttpRequestException(
                $"Create expenses in bulk failed: {(int)resp.StatusCode} {resp.ReasonPhrase}. Body: {body}");
        }

    }
    public async Task UpdateAsync(ExpenseDtoUpdate dto)
    {
        var resp = await _httpClient.PutAsJsonAsync("Expense", dto);

        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync();
            throw new HttpRequestException(
                $"Create expense failed: {(int)resp.StatusCode} {resp.ReasonPhrase}. Body: {body}");
        }
    }

    public async Task DeleteAsync(Guid id)
    {
        var resp = await _httpClient.DeleteAsync($"Expense/{id}");

        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Delete expense with id: {id} failed: {(int)resp.StatusCode} {resp.ReasonPhrase}. Body: {body}");
        }
    }

}
