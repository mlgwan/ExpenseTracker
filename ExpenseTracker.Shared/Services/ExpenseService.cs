using ExpenseTracker.API.Data;
using ExpenseTracker.API.Entities;
using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Services.Interfaces;
using ExpenseTracker.Shared.Utils;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Shared.Services;

// The single implementation of expense business rules. ExpenseTracker.API's ExpenseController
// registers this over HTTP for the web frontend to call; ExpenseTracker.Frontend.Mobile
// registers it directly, in-process, against its own local SQLite database.
public class ExpenseService : IExpenseService
{
    private readonly ExpenseTrackerDBContext _dbContext;

    public ExpenseService(ExpenseTrackerDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<ExpenseDtoRead>> GetAllAsync()
    {
        return await _dbContext.Expenses
            .AsNoTracking()
            .Select(e => new ExpenseDtoRead(
                e.Id,
                e.ItemId,
                e.Cost,
                e.Date,
                e.Item != null ? e.Item.Name : null))
            .ToListAsync();
    }

    public async Task<ExpenseDtoRead> GetByIdAsync(Guid id)
    {
        var expense = await _dbContext.Expenses
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new ExpenseDtoRead(
                e.Id,
                e.ItemId,
                e.Cost,
                e.Date,
                e.Item != null ? e.Item.Name : null))
            .FirstOrDefaultAsync();

        if (expense is null)
            throw new KeyNotFoundException($"Expense with Id: {id} not found.");

        return expense;
    }

    public async Task CreateAsync(ExpenseDtoCreate dto)
    {
        Validator.ValidateObject(dto, new ValidationContext(dto), validateAllProperties: true);

        if (dto.ItemId != null)
        {
            var itemExists = await _dbContext.Items.AnyAsync(i => i.Id == dto.ItemId);
            if (!itemExists)
                throw new KeyNotFoundException($"Item with Id: {dto.ItemId} not found.");
        }

        var entity = new ExpenseEntity
        {
            Id = Guid.NewGuid(),
            ItemId = dto.ItemId,
            Cost = dto.Cost,
            Date = dto.Date.ToUtcSafe()
        };

        _dbContext.Expenses.Add(entity);
        await _dbContext.SaveChangesAsync();
    }

    public async Task CreateInBulkAsync(List<ExpenseDtoCreate> dtos)
    {
        if (dtos.Count == 0)
            throw new ArgumentException("No expenses provided.");

        foreach (var dto in dtos)
        {
            Validator.ValidateObject(dto, new ValidationContext(dto), validateAllProperties: true);
        }

        var itemIds = dtos
            .Where(x => x.ItemId.HasValue)
            .Select(x => x.ItemId!.Value)
            .Distinct()
            .ToList();

        var existingItemIds = await _dbContext.Items
            .Where(i => itemIds.Contains(i.Id))
            .Select(i => i.Id)
            .ToListAsync();

        var missingIds = itemIds.Except(existingItemIds).ToList();
        if (missingIds.Any())
            throw new KeyNotFoundException($"Items not found: {string.Join(", ", missingIds)}");

        var entities = dtos.Select(dto => new ExpenseEntity
        {
            Id = Guid.NewGuid(),
            ItemId = dto.ItemId,
            Cost = dto.Cost,
            Date = dto.Date.ToUtcSafe()
        }).ToList();

        _dbContext.Expenses.AddRange(entities);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(ExpenseDtoUpdate dto)
    {
        Validator.ValidateObject(dto, new ValidationContext(dto), validateAllProperties: true);

        var expense = await _dbContext.Expenses.FindAsync(dto.Id);
        if (expense is null)
            throw new KeyNotFoundException($"Expense with Id: {dto.Id} not found.");

        if (dto.ItemId != null)
        {
            var itemExists = await _dbContext.Items.AnyAsync(i => i.Id == dto.ItemId);
            if (!itemExists)
                throw new KeyNotFoundException($"Item with Id: {dto.ItemId} not found.");
        }

        expense.ItemId = dto.ItemId;
        expense.Cost = dto.Cost;
        expense.Date = dto.Date.ToUtcSafe();

        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var expense = await _dbContext.Expenses.FindAsync(id);
        if (expense is null)
            throw new KeyNotFoundException($"No Expense was found with the ID: {id}");

        _dbContext.Expenses.Remove(expense);
        await _dbContext.SaveChangesAsync();
    }
}
