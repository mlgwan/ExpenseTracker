using ExpenseTracker.Shared.Dto.Expense;
using System.Net.Http;

namespace ExpenseTracker.Frontend.Services;

public interface IExpenseService
{
    Task<IEnumerable<ReadExpenseDto>> GetAllAsync();
    Task<ReadExpenseDto> GetById(Guid id);

    Task CreateAsync(CreateExpenseDto dto);
}
