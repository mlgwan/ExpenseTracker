using ExpenseTracker.Shared.Dto.Expense;

namespace ExpenseTracker.Frontend.Services;

public class ExpenseService : IExpenseService
{
    private readonly HttpClient _httpClient;

    public ExpenseService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<ReadExpenseDto>> GetAllAsync()
    {
        Console.WriteLine("Calling API...");

        var result = await _httpClient.GetFromJsonAsync<IEnumerable<ReadExpenseDto>>("Expense");

        Console.WriteLine($"Result: {(result == null ? "null" : string.Join(", ", result.Select(r => r.ItemName)))}");

        return result ?? [];
    }

    public async Task<ReadExpenseDto> GetById(Guid id)
    {
        return await _httpClient.GetFromJsonAsync<ReadExpenseDto>($"Expense/{id}");
    }

    public async Task CreateAsync(CreateExpenseDto dto)
    {
        await _httpClient.PostAsJsonAsync("Expense", dto);
    }
}
