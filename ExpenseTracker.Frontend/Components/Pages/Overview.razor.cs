using ExpenseTracker.Frontend.ViewModels;
using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Dto.ItemCategory;
using Microsoft.JSInterop;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace ExpenseTracker.Frontend.Components.Pages;
public partial class Overview
{
    private bool _showScanImageModal;
    private bool _showCreateExpenseModal;
    private bool _showUpdateExpenseModal;
    private bool _showCreateItemModal;
    private bool _showUpdateItemModal;
    private bool _showCreateItemCategoryModal;
    private bool _showUpdateItemCategoryModal;
    private bool _saving;

    private List<ExpenseDtoRead> _expenses = new();
    private List<ItemDtoRead> _items = new();
    private List<ItemCategoryDtoRead> _itemCategories = new();

    private Dictionary<Guid, int>? _itemCountByCategoryMap = new();
    private List<ItemListDto> _createModalItems = new();
    private List<ItemCategoryListDto> _createModalItemCategories = new();

    private ItemFormData? _itemInitialForCreate;

    private ExpenseFormData? _expenseInitialForUpdate;
    private ItemFormData? _itemInitialForUpdate;
    private ItemCategoryFormData? _itemCategoryInitialForUpdate;


    private IEnumerable<ExpenseYearGroup> GroupedExpenses =>
    _expenses.OrderByDescending(e => e.Date)
        .GroupBy(e => e.Date.Year)
        .Select(year => new ExpenseYearGroup
        {
            Year = year.Key,
            Months = year
                    .GroupBy(e => e.Date.Month)
                    .OrderByDescending(m => m.Key)
                    .Select(month => new ExpenseMonthGroup
                    {
                        Month = new DateTime(year.Key, month.Key, 1),

                        Days = month
                                .GroupBy(e => DateOnly.FromDateTime(e.Date))
                                .OrderByDescending(d => d.Key)
                                .Select(day => new ExpenseDayGroup
                                {
                                    Day = day.Key,
                                    Expenses = day.ToList()
                                })
                                .ToList()
                    })
                    .ToList()
        });

    private IEnumerable<ItemCategoryGroup> GroupedItems =>
    _itemCategories
        .OrderBy(c => c.Name)
        .Select(category => new ItemCategoryGroup
        {
            Category = category,

            Items = _items
                .Where(i => i.ItemCategoryId == category.Id)
                .OrderBy(i => i.Name)
                .ToList()
        });

    private bool _loading;
    private string? _error;

    private bool _showDeleteModal;
    private bool _deleting;
    private Guid _deleteTargetId;
    private string? _deleteMessage;

    private Func<Guid, Task>? _currentDeleteAction;

    private Guid _selectedExpenseId = Guid.Empty;
    private Guid _selectedItemId = Guid.Empty;
    private Guid _selectedItemCategoryId = Guid.Empty;

    protected override async Task OnInitializedAsync()
    {

    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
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

                _itemCountByCategoryMap = new Dictionary<Guid, int>();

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
                StateHasChanged();
            }
        }
       
    }
    protected async void DownloadExpensesAsCsv()
    {
        char separator = ';';

        // for performance
        var lookup = _expenses.ToDictionary(
                e => (e.Date, e.ItemName),
                e => e.Cost
            );

        var itemNames = _expenses
            .OrderBy(e => 
                (_items.Find(i => i.Name == e.ItemName) 
                ?? new ItemDtoRead(Guid.Empty,string.Empty,Guid.Empty,string.Empty)
                ).ItemCategoryName) 
            .Select(e => e.ItemName)
            .Distinct()
            .ToList();

        var dates = _expenses.Select(e => e.Date)
            .Distinct()
            .OrderBy(d => d)
            .ToList();

        var lines = new List<string>
        {
            $"Date{separator}" + string.Join(separator, itemNames) // header row
        };

        foreach (var date in dates)
        {
            var row = new List<string> { date.ToShortDateString() };

            foreach (var itemName in itemNames)
            {
                lookup.TryGetValue((date, itemName), out var cost); ;
                row.Add(cost.ToString() ?? "");
            }

            lines.Add(string.Join(separator, row));
        }

        var csv = string.Join(Environment.NewLine, lines);

        var bytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(csv))
                .ToArray();
               
        // Download
        await JS.InvokeVoidAsync("downloadCsvFile", "data", bytes);
    }
    protected void OpenScanImage() => _showScanImageModal = true;
    protected void OpenCreateExpense() => _showCreateExpenseModal = true;
    protected void OpenCreateItem(Guid categoryId){
        _itemInitialForCreate = new(categoryId, "");
        _showCreateItemModal= true;
    }
    protected void OpenCreateItemCategory() => _showCreateItemCategoryModal= true;
    private void OpenEditExpense(ExpenseDtoRead exp)
    {
        _selectedExpenseId = exp.Id;
        _expenseInitialForUpdate = new(exp.ItemId, exp.Cost, exp.Date.ToLocalTime());
        _showUpdateExpenseModal = true;
    }
    private void OpenEditItem(ItemDtoRead item)
    {
        _selectedItemId = item.Id;
        _itemInitialForUpdate = new(item.ItemCategoryId, item.Name);
        _showUpdateItemModal = true;
    }
    private void OpenEditItemCategory(ItemCategoryDtoRead ic)
    {
        _selectedItemCategoryId = ic.Id;
        _itemCategoryInitialForUpdate = new(ic.Name);
        _showUpdateItemCategoryModal = true;
    }
    private void OpenDeleteExpense(Guid id)
    {
        _deleteTargetId = id;
        _deleteMessage = "Are you sure you want to delete this expense?";
        _currentDeleteAction = async (guid) =>
        {
            try
            {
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
            try
            {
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
    protected void CloseScanImage()
    {
        _expenseInitialForUpdate = new ExpenseFormData(null, 0, DateTime.Today);
        _showScanImageModal = false;
    }
    protected void CloseCreateExpense() {
        _expenseInitialForUpdate = new ExpenseFormData(null, 0, DateTime.Today);
        _showCreateExpenseModal = false; 
    }
    protected void CloseUpdateExpense()
    {
        _expenseInitialForUpdate = new ExpenseFormData(null, 0, DateTime.Today);
        _showUpdateExpenseModal = false;
    }
    protected void CloseCreateItem() {
        _itemInitialForUpdate = new ItemFormData(Guid.Empty, "");
        _showCreateItemModal = false; }
    protected void CloseUpdateItem()
    {
        _itemInitialForUpdate = new ItemFormData(Guid.Empty, "");
        _showUpdateItemModal = false;
    }
    protected void CloseCreateItemCategory() {
        _itemCategoryInitialForUpdate = new ItemCategoryFormData(string.Empty);
        _showCreateItemCategoryModal = false; 
    }
    protected void CloseUpdateItemCategory()
    {
        _itemCategoryInitialForUpdate = new ItemCategoryFormData(string.Empty);
        _showUpdateItemCategoryModal = false;

    }
    private void CloseDeleteModal() => _showDeleteModal = false;

    private async Task HandleScanImageAsync(List<ExpenseFormData> data)
    {
        _saving = true;
        try
        {
            var dtos = new List<ExpenseDtoCreate>();
            foreach (var expense in data)
            {
                var dto = new ExpenseDtoCreate(
                    expense.ItemId,
                    expense.Cost,
                    expense.DateUtc // already UTC
                );
                dtos.Add(dto);
            }


            await ExpenseService.CreateInBulkAsync(dtos);
            _expenses = (await ExpenseService.GetAllAsync()).ToList();
            CloseScanImage();
        }
        finally
        {
            _saving = false;
            await InvokeAsync(StateHasChanged);
        }
    }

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
    private async Task HandleCreateItemAsync(ItemFormData data)
    {
        _saving = true;
        try
        {
            var dto = new ItemDtoCreate(
                data.Name,
                data.ItemCategoryId
            );

            await ItemService.CreateAsync(dto);
            _items = (await ItemService.GetAllAsync()).ToList();
            CloseCreateItem();
        }
        finally
        {
            UpdateVmData();
            _saving = false;
            await InvokeAsync(StateHasChanged);
        }
    }
    private async Task HandleCreateItemCategoryAsync(ItemCategoryFormData data)
    {
        _saving = true;
        try
        {
            var dto = new ItemCategoryDtoCreate(data.Name);

            await ItemCategoryService.CreateAsync(dto);
            _itemCategories = (await ItemCategoryService.GetAllAsync()).ToList();
            _showCreateItemCategoryModal = false;
        }
        finally
        {
            UpdateVmData(); 
            await InvokeAsync(StateHasChanged);
            _saving = false;
        }
    }
    private async Task HandleUpdateExpenseAsync(ExpenseFormData data)
    {
        if (_selectedExpenseId == Guid.Empty) return;

        _saving = true;
        try
        {
            var dto = new ExpenseDtoUpdate(_selectedExpenseId, data.ItemId, data.Cost, data.DateUtc);
            await ExpenseService.UpdateAsync(dto);
            _showUpdateExpenseModal = false; 
            await InvokeAsync(StateHasChanged);
            _expenses = (await ExpenseService.GetAllAsync()).ToList();
        }
        finally
        {
            _saving = false;
            await InvokeAsync(StateHasChanged);
        }
    }
    private async Task HandleUpdateItemAsync(ItemFormData data)
    {
        if (_selectedItemId == Guid.Empty) return;

        _saving = true;
        try
        {
            var dto = new ItemDtoUpdate(_selectedItemId, data.Name, data.ItemCategoryId);
            await ItemService.UpdateAsync(dto);
            _showUpdateItemModal = false;
            await InvokeAsync(StateHasChanged);
            _items = (await ItemService.GetAllAsync()).ToList();
        }
        finally
        {
            _saving = false;
            UpdateVmData();
            await InvokeAsync(StateHasChanged);
        }
    }
    private async Task HandleUpdateItemCategoryAsync(ItemCategoryFormData data)
    {
        if (_selectedItemCategoryId == Guid.Empty) return;

        _saving = true;
        try
        {
            var dto = new ItemCategoryDtoUpdate(_selectedItemCategoryId, data.Name);
            await ItemCategoryService.UpdateAsync(dto);
            _showUpdateItemCategoryModal = false;
            await InvokeAsync(StateHasChanged);
            _itemCategories = (await ItemCategoryService.GetAllAsync()).ToList();
        }
        finally
        {
            _saving = false; 
            UpdateVmData();
            await InvokeAsync(StateHasChanged);
        }
    }




    private async void UpdateVmData()
    {
        var itemData = await ItemService.GetAllAsync();
        _createModalItems = itemData.Select(i => new ItemListDto
        {
            Id = i.Id,
            Name = i.Name
        })
        .ToList();

        var itemCategoryData = await ItemCategoryService.GetAllAsync();
        _createModalItemCategories = itemCategoryData.Select(ic => new ItemCategoryListDto
        {
            Id = ic.Id,
            Name = ic.Name,
        }).OrderBy(ic => ic.Name).ToList();
    }

}
