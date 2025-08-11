using ExpenseTracker.Shared.DTOs.Expense;

namespace ExpenseTracker.Frontend.Services
{
    public class ExpenseService
    {
        private readonly HttpClient _httpClient;

        public ExpenseService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<ReadExpenseDTO>> GetAllExpensesAsync()
        {
            return await _httpClient.GetFromJsonAsync<IEnumerable<ReadExpenseDTO>>("api/expense");
        }
        public async Task<ReadExpenseDTO> GetExpense(Guid id)
        {
            return await _httpClient.GetFromJsonAsync<ReadExpenseDTO>($"api/expense/{id}");
        }

        public async Task CreateExpenseAsync(CreateExpenseDTO dto)
        {
            await _httpClient.PostAsJsonAsync("api/expense", dto);
        }
    }
}
