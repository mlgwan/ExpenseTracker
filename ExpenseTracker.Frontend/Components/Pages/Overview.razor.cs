using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Dto.ItemCategory;
using ExpenseTracker.Shared.Utils;
using System.Xml.Linq;

namespace ExpenseTracker.Frontend.Components.Pages;

public partial class Overview
{
    private bool _showCreate;
    private bool _saving;

    private List<ExpenseDtoRead> _expenses = new();
    private List<ItemDtoRead> _items = new();
    private List<ItemCategoryDtoRead> _itemCategories= new();
    private Dictionary<Guid, int>? _itemCountByCategoryMap = new();
    private List<CreateExpenseModal.ItemListDto> _modalItems = new();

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

            foreach (ItemCategoryDtoRead ic in itemCategoryData)
            {
                var itemsByCategory = await ItemService.GetByCategoryIdAsync(ic.Id);
                _itemCountByCategoryMap.Add(ic.Id, itemsByCategory.Count());
            }

            // Map your real item dto to the lightweight dropdown dto if needed
            var itemDtos = await ItemService.GetAllAsync();
            _modalItems = itemDtos.Select(i => new CreateExpenseModal.ItemListDto { 
                Id = i.Id, 
                Name = i.Name})
            .ToList();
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

    protected void OpenCreate() => _showCreate = true;
    protected void CloseCreate() => _showCreate = false;

    private async Task HandleCreateAsync(ExpenseDtoCreate dto)
    {
        _saving = true;
        try
        {
            await ExpenseService.CreateAsync(dto);
            _expenses = (await ExpenseService.GetAllAsync()).ToList();
            _showCreate = false;
        }
        finally
        {
            _saving = false;
        }
    }
}
