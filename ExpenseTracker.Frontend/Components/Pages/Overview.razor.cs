using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Dto.ItemCategory;

namespace ExpenseTracker.Frontend.Components.Pages;

public partial class Overview
{
    private bool _showCreateExpenseModal;
    private bool _showUpdateExpenseModal;
    private bool _showCreateItem;
    private bool _showCreateItemCategory;
    private bool _saving;

    private List<ExpenseDtoRead> _expenses = new();
    private List<ItemDtoRead> _items = new();
    private List<ItemCategoryDtoRead> _itemCategories= new();

    private Dictionary<Guid, int>? _itemCountByCategoryMap = new();
    private List<ItemListDto> _createModalItems = new();
    private List<CreateItemModal.ItemCategoryListDto> _createModalItemCategories = new();

    private ExpenseFormData _expenseInitialForUpdate;


    private bool _loading;
    private string? _error;

    private bool _showDeleteModal;
    private bool _deleting;
    private Guid _deleteTargetId;
    private string? _deleteMessage;

    private Func<Guid, Task>? _currentDeleteAction;

    private Guid _selectedExpenseId = Guid.Empty;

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

    protected void OpenCreateExpense() => _showCreateExpenseModal = true;
    protected void OpenCreateItem() => _showCreateItem= true;
    protected void OpenCreateItemCategory() => _showCreateItemCategory= true;
    protected void CloseCreateExpense() {
        _expenseInitialForUpdate = new ExpenseFormData(null, 0, DateTime.Today);
        _showCreateExpenseModal = false; 
    }

    protected void CloseUpdateExpense()
    {
        _expenseInitialForUpdate = new ExpenseFormData(null, 0, DateTime.Today);
        _showUpdateExpenseModal = false;
    }
    protected void CloseCreateItem() => _showCreateItem= false;
    protected void CloseCreateItemCategory() => _showCreateItemCategory = false;

    private async Task HandleCreateExpenseAsync(ExpenseFormData data)
    {
        _saving = true;
        try
        {
            var dto = new ExpenseDtoCreate(
                data.ItemId,
                data.Cost,
                data.DateUtc // already UTC
            );


            await ExpenseService.CreateAsync(dto);
            _expenses = (await ExpenseService.GetAllAsync()).ToList();
            CloseCreateExpense();
        }
        finally {
            _saving = false;
            await InvokeAsync(StateHasChanged);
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

    private void OpenEditExpense(ExpenseDtoRead exp)
    {
        _selectedExpenseId = exp.Id;
        _expenseInitialForUpdate = new(exp.ItemId, exp.Cost, exp.Date.ToLocalTime());
        _showUpdateExpenseModal = true;
    }
    private void OpenEditItem(Guid id) { /* ... */ }
    private void OpenEditItemCategory(Guid id) { /* ... */ }

    private async Task HandleUpdateExpenseAsync(ExpenseFormData data)
    {
        if (_selectedExpenseId == Guid.Empty) return;

        _saving = true; 
        try
        {
            var dto = new ExpenseDtoUpdate(_selectedExpenseId, data.ItemId, data.Cost, data.DateUtc);
            await ExpenseService.UpdateAsync(dto);
            _showUpdateExpenseModal = false; await InvokeAsync(StateHasChanged);
            _expenses = (await ExpenseService.GetAllAsync()).ToList();
        }
        finally { 
            _saving = false; await InvokeAsync(StateHasChanged);
        }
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
        _createModalItems = itemData.Select(i => new ItemListDto
        {
            Id = i.Id,
            Name = i.Name
        })
        .ToList();

        var itemCategoryData = await ItemCategoryService.GetAllAsync();
        _createModalItemCategories = itemCategoryData.Select(ic => new CreateItemModal.ItemCategoryListDto
        {
            Id = ic.Id,
            Name = ic.Name,
        }).ToList();
    }

}
