using ExpenseTracker.Frontend.Services.Interfaces;
using ExpenseTracker.Shared.Dto.Expense;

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
        await _httpClient.PostAsJsonAsync("Expense", dto);
    }
}
