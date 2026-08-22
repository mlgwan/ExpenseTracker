using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Services.Interfaces;
using System.Net.Http.Json;

namespace ExpenseTracker.Frontend.Services;

// Talks to ExpenseTracker.API over HTTP -- this frontend is a separate deployable with no
// direct database access. ExpenseTracker.Shared.Services.ExpenseService is the actual
// implementation of the business rules this proxies to; ExpenseTracker.Frontend.Mobile
// registers that one directly instead of this, since it has its own local database.
public class HttpExpenseService : IExpenseService
{
    private readonly HttpClient _httpClient;

    public HttpExpenseService(IHttpClientFactory factory)
    {
        _httpClient = factory.CreateClient("ApiClient");
    }

    public async Task<IEnumerable<ExpenseDtoRead>> GetAllAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<IEnumerable<ExpenseDtoRead>>("Expense");
        if (response != null)
        {
            return response;
        }
        else
        {
            throw new DataMisalignedException($"Model {nameof(ExpenseDtoRead)} did not match what the API returns in Method {nameof(GetAllAsync)}.");
        }
    }

    public async Task<ExpenseDtoRead> GetByIdAsync(Guid id)
    {
        var response = await _httpClient.GetFromJsonAsync<ExpenseDtoRead>($"Expense/{id}");
        if (response != null)
        {
            return response;
        }
        else
        {
            throw new DataMisalignedException($"Model {nameof(ExpenseDtoRead)} did not match what the API returns in Method {nameof(GetByIdAsync)}.");
        }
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
