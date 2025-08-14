using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Dto.ItemCategory;

namespace ExpenseTracker.Frontend.Components.Pages;

public partial class Overview
{
    private bool _showCreateExpense;
    private bool _showCreateItem;
    private bool _showCreateItemCategory;
    private bool _saving;

    private List<ExpenseDtoRead> _expenses = new();
    private List<ItemDtoRead> _items = new();
    private List<ItemCategoryDtoRead> _itemCategories= new();
    private Dictionary<Guid, int>? _itemCountByCategoryMap = new();
    private List<CreateExpenseModal.ItemListDto> _createModalExpenses = new();
    private List<CreateItemModal.ItemCategoryListDto> _createModalItems = new();
    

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

            UpdateVmData();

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

    protected void OpenCreateExpense() => _showCreateExpense = true;
    protected void OpenCreateItem() => _showCreateItem= true;
    protected void OpenCreateItemCategory() => _showCreateItemCategory= true;
    protected void CloseCreateExpense() => _showCreateExpense = false;
    protected void CloseCreateItem() => _showCreateItem= false;
    protected void CloseCreateItemCategory() => _showCreateItemCategory = false;

    private async Task HandleCreateExpenseAsync(ExpenseDtoCreate dto)
    {
        _saving = true;
        try
        {
            await ExpenseService.CreateAsync(dto);
            _expenses = (await ExpenseService.GetAllAsync()).ToList();
            _showCreateExpense = false;
        }
        finally
        {
            await InvokeAsync(StateHasChanged);
            _saving = false;
        }
    }
    private async Task HandleCreateItemAsync(ItemDtoCreate dto)
    {
        _saving = true;
        try
        {
            await ItemService.CreateAsync(dto);
            _items = (await ItemService.GetAllAsync()).ToList();
            _showCreateItem = false;
        }
        finally
        {
            UpdateVmData();
            await InvokeAsync(StateHasChanged);
            _saving = false;
        }
    }
    private async Task HandleCreateItemCategoryAsync(ItemCategoryDtoCreate dto)
    {
        _saving = true;
        try
        {
            await ItemCategoryService.CreateAsync(dto);
            _itemCategories = (await ItemCategoryService.GetAllAsync()).ToList();
            _showCreateItemCategory = false;
        }
        finally
        {
            UpdateVmData(); 
            await InvokeAsync(StateHasChanged);
            _saving = false;
        }
    }

    private void OpenEditExpense(Guid id)
    {
        // TODO: Open an EditExpenseModal and pass the ID
    }
    private void OpenEditItem(Guid id) { /* ... */ }
    private void OpenEditItemCategory(Guid id) { /* ... */ }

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
                UpdateVmData();
                await InvokeAsync(StateHasChanged);
            }
    };
        _showDeleteModal = true;
    }
    private void OpenDeleteItemCategory(Guid id)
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
                UpdateVmData();
                await InvokeAsync(StateHasChanged);
            }


        };
        _showDeleteModal = true;
    }

    private void CloseDeleteModal() => _showDeleteModal = false;

    private async void UpdateVmData()
    {
        // Map your real item dto to the lightweight dropdown dto if needed
        var itemData = await ItemService.GetAllAsync();
        _createModalExpenses = itemData.Select(i => new CreateExpenseModal.ItemListDto
        {
            Id = i.Id,
            Name = i.Name
        })
        .ToList();

        var itemCategoryData = await ItemCategoryService.GetAllAsync();
        _createModalItems = itemCategoryData.Select(ic => new CreateItemModal.ItemCategoryListDto
        {
            Id = ic.Id,
            Name = ic.Name,
        }).ToList();
    }

}
