using ExpenseTracker.API.Data;
using ExpenseTracker.API.Entities;
using ExpenseTracker.Shared.Dto.ItemCategory;
using ExpenseTracker.Shared.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Shared.Services;

// See ExpenseService for the pattern this follows.
public class ItemCategoryService : IItemCategoryService
{
    private readonly ExpenseTrackerDBContext _dbContext;

    public ItemCategoryService(ExpenseTrackerDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<ItemCategoryDtoRead>> GetAllAsync()
    {
        return await _dbContext.ItemCategories
            .AsNoTracking()
            .Select(ic => new ItemCategoryDtoRead(ic.Id, ic.Name))
            .ToListAsync();
    }

    public async Task<ItemCategoryDtoRead?> GetByIdAsync(Guid id)
    {
        return await _dbContext.ItemCategories
            .AsNoTracking()
            .Where(ic => ic.Id == id)
            .Select(ic => new ItemCategoryDtoRead(ic.Id, ic.Name))
            .FirstOrDefaultAsync();
    }

    public async Task<ItemCategoryDtoRead?> GetByNameAsync(string name)
    {
        return await _dbContext.ItemCategories
            .AsNoTracking()
            .Where(ic => ic.Name == name)
            .Select(ic => new ItemCategoryDtoRead(ic.Id, ic.Name))
            .FirstOrDefaultAsync();
    }

    public async Task CreateAsync(ItemCategoryDtoCreate dto)
    {
        var itemCategory = new ItemCategoryEntity
        {
            Id = Guid.NewGuid(),
            Name = dto.Name
        };

        _dbContext.ItemCategories.Add(itemCategory);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(ItemCategoryDtoUpdate dto)
    {
        var itemCategory = await _dbContext.ItemCategories.FindAsync(dto.Id);
        if (itemCategory is null)
            throw new KeyNotFoundException($"Item Category with Id: {dto.Id} not found.");

        itemCategory.Name = dto.Name;

        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var itemCategory = await _dbContext.ItemCategories.FindAsync(id);
        if (itemCategory is null)
            throw new KeyNotFoundException($"No itemCategory was found with the ID: {id}");

        _dbContext.ItemCategories.Remove(itemCategory);
        await _dbContext.SaveChangesAsync();
    }
}
