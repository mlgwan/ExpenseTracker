using ExpenseTracker.Shared.Dto.Expense;

namespace ExpenseTracker.Frontend.Services.Interfaces;

public interface IExpenseService
{
    Task<IEnumerable<ExpenseDtoRead>> GetAllAsync();
    Task<ExpenseDtoRead> GetById(Guid id);

    Task CreateAsync(ExpenseDtoCreate dto);
    Task CreateInBulkAsync(List<ExpenseDtoCreate> dtos);

    Task UpdateAsync(ExpenseDtoUpdate dto);

    Task DeleteAsync(Guid id);
}
