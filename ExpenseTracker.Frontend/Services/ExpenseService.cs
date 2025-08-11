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

        return await _httpClient.GetFromJsonAsync<IEnumerable<ReadExpenseDto>>("Expense");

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
