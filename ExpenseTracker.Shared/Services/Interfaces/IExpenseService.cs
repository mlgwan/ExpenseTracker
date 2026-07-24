using ExpenseTracker.Shared.Dto.Expense;

namespace ExpenseTracker.Shared.Services.Interfaces;

public interface IExpenseService
{
    Task<IEnumerable<ExpenseDtoRead>> GetAllAsync();
    Task<ExpenseDtoRead> GetByIdAsync(Guid id);

    Task CreateAsync(ExpenseDtoCreate dto);
    Task CreateInBulkAsync(List<ExpenseDtoCreate> dtos);

    Task UpdateAsync(ExpenseDtoUpdate dto);

    Task DeleteAsync(Guid id);
}
