using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Dto.ItemCategory;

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

    private bool _showDeleteModal;
    private bool _deleting;
    private Guid _deleteTargetId;
    private string? _deleteMessage;

    private Func<Guid, Task>? _currentDeleteAction;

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

    private void OpenEditExpense(Guid id)
    {
        // TODO: Open an EditExpenseModal and pass the ID
    }

    private void OpenDeleteExpense(Guid id)
    {
        _deleteTargetId = id;
        _deleteMessage = "Are you sure you want to delete this expense?";
        _currentDeleteAction = async (guid) =>
        {
            try {           
            await ExpenseService.DeleteAsync(guid);
            _expenses = (await ExpenseService.GetAllAsync()).ToList();
            _showDeleteModal = false;
        }
            finally
            {
            _deleting = false;
            _showDeleteModal = false;
                await InvokeAsync(StateHasChanged);
            }
    };
        _showDeleteModal = true;
    }


    private void OpenEditItem(Guid id) { /* ... */ }
    private void OpenDeleteItem(Guid id)
    {
        _deleteTargetId = id;
        _deleteMessage = "Are you sure you want to delete this item?";
        _currentDeleteAction = async (guid) =>
        {
            try { 
            await ItemService.DeleteAsync(guid);
            _items = (await ItemService.GetAllAsync()).ToList();
            _showDeleteModal = false;
        }
            finally
            {
            _deleting = false;
            _showDeleteModal = false;
                await InvokeAsync(StateHasChanged);
            }
    };
        _showDeleteModal = true;
    }
    private void OpenEditCategory(Guid id) { /* ... */ }
    private void OpenDeleteCategory(Guid id)
    {
        _deleteTargetId = id;
        _deleteMessage = "Are you sure you want to delete this category?";
        _currentDeleteAction = async (guid) =>
        {
            try
            {    
                await ItemCategoryService.DeleteAsync(guid);
                _itemCategories = (await ItemCategoryService.GetAllAsync()).ToList();
            }
            finally
            {
                _deleting = false;
                _showDeleteModal = false;
                await InvokeAsync(StateHasChanged);
            }


        };
        _showDeleteModal = true;
    }

    private void CloseDeleteModal() => _showDeleteModal = false;

}
