using ExpenseTracker.API.Data;
using ExpenseTracker.API.Entities;
using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Shared.Services;

// See ExpenseService for the pattern this follows.
public class ItemService : IItemService
{
    private readonly ExpenseTrackerDBContext _dbContext;

    public ItemService(ExpenseTrackerDBContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<ItemDtoRead>> GetAllAsync()
    {
        return await _dbContext.Items
            .AsNoTracking()
            .Select(i => new ItemDtoRead(
                i.Id,
                i.Name,
                i.ItemCategoryId,
                i.ItemCategory != null ? i.ItemCategory.Name : ""))
            .ToListAsync();
    }

    public async Task<ItemDtoRead> GetByIdAsync(Guid id)
    {
        var item = await _dbContext.Items
            .AsNoTracking()
            .Where(i => i.Id == id)
            .Select(i => new ItemDtoRead(
                i.Id,
                i.Name,
                i.ItemCategoryId,
                i.ItemCategory != null ? i.ItemCategory.Name : ""))
            .FirstOrDefaultAsync();

        if (item is null)
            throw new KeyNotFoundException($"Item with Id: {id} not found.");

        return item;
    }

    public async Task<IEnumerable<ItemDtoRead>> GetByCategoryIdAsync(Guid categoryId)
    {
        return await _dbContext.Items
            .AsNoTracking()
            .Where(i => i.ItemCategoryId == categoryId)
            .Select(i => new ItemDtoRead(
                i.Id,
                i.Name,
                i.ItemCategoryId,
                i.ItemCategory != null ? i.ItemCategory.Name : ""))
            .ToListAsync();
    }

    public async Task<Guid> CreateAsync(ItemDtoCreate dto)
    {
        var itemCategoryExists = await _dbContext.ItemCategories.AnyAsync(c => c.Id == dto.ItemCategoryId);
        if (!itemCategoryExists)
            throw new KeyNotFoundException("ItemCategory not found.");

        var item = new ItemEntity
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            ItemCategoryId = dto.ItemCategoryId
        };

        _dbContext.Items.Add(item);
        await _dbContext.SaveChangesAsync();

        return item.Id;
    }

    public async Task UpdateAsync(ItemDtoUpdate dto)
    {
        var item = await _dbContext.Items.FindAsync(dto.Id);
        if (item is null)
            throw new KeyNotFoundException($"Item with Id: {dto.Id} not found.");

        if (!dto.ItemCategoryId.Equals(Guid.Empty))
        {
            var itemCategoryExists = await _dbContext.ItemCategories.AnyAsync(c => c.Id == dto.ItemCategoryId);
            if (!itemCategoryExists)
                throw new KeyNotFoundException($"Item Category with Id: {dto.ItemCategoryId} not found.");
        }

        item.Name = dto.Name;
        item.ItemCategoryId = dto.ItemCategoryId;

        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var item = await _dbContext.Items.FindAsync(id);
        if (item is null)
            throw new KeyNotFoundException($"No item was found with the ID: {id}");

        _dbContext.Items.Remove(item);
        await _dbContext.SaveChangesAsync();
    }
}
