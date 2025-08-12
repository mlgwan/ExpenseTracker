using ExpenseTracker.Shared.Dto.Expense;
using System.Net.Http;

namespace ExpenseTracker.Frontend.Services.Interfaces;

public interface IExpenseService
{
    Task<IEnumerable<ExpenseDtoRead>> GetAllAsync();
    Task<ExpenseDtoRead> GetById(Guid id);

    Task CreateAsync(ExpenseDtoCreate dto);
}
