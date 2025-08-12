using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Dto.ItemCategory;

namespace ExpenseTracker.Frontend.Components.Pages;

public partial class Overview
{
    private List<ReadExpenseDto> _expenses = new();
    private List<ReadItemDto> _items = new();
    private List<ReadItemCategoryDto> _itemCategories= new();
    private Dictionary<Guid, int>? _itemCountByCategoryMap = new();
    private bool _loading;
    private string? _error;

    protected override async Task OnInitializedAsync()
    {
        _error = null;
        _loading = true;
        try
        {
            var expenseData = await ExpenseService.GetAllAsync();
            var itemData = await ItemService.GetAllAsync();
            var itemCategoryData = await ItemCategoryService.GetAllAsync();
            _expenses = expenseData.ToList();
            _items = itemData.ToList();
            _itemCategories = itemCategoryData.ToList();

            foreach (ReadItemCategoryDto ic in itemCategoryData)
            {
                var itemsByCategory = await ItemService.GetByCategoryIdAsync(ic.Id);
                _itemCountByCategoryMap.Add(ic.Id, itemsByCategory.Count());
            }
            
        }
        catch (Exception ex)
        {
            _error = ex.ToString();
        }
        finally
        {
            _loading = false;
        }
    }
}
