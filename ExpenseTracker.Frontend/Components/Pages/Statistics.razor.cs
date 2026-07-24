using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Dto.ItemCategory;
using ExpenseTracker.Shared.Services;
using MudBlazor;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ExpenseTracker.Frontend.Components.Pages
{
    public partial class Statistics
    {

        private PieChartOptions options = new PieChartOptions() {
            ShowToolTips = true,
            ShowValues = true,
            TooltipTitleFormat = "{{Y_VALUE}} - {{X_VALUE}}€"
        };

        private List<ExpenseDtoRead> _expenses = new();
        private List<ItemDtoRead> _items = new();
        private List<ItemCategoryDtoRead> _itemCategories = new();

        private bool _loading;
        private string? _error;

        private int Index = -1; //default value cannot be 0 -> first selectedindex is 0.

        double totalExpenseSum = 0;
        double[] data = {  };
        string[] labels = {  };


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

                    var jointData = from i in _items
                                     join ic in _itemCategories on
                                     i.ItemCategoryId equals ic.Id
                                     join e in _expenses on
                                     i.Id equals e.ItemId
                                     select new
                                     {
                                         i.ItemCategoryName,
                                         i.Name,
                                         e.Cost,
                                         e.Date
                                     };

                    var expensesByItemCategory = jointData.GroupBy(jd => jd.ItemCategoryName).OrderBy(jd => jd.Key)
                                                            .Select(jdg => new
                                                            {
                                                                ItemCategoryName = jdg.Key,
                                                                Total = jdg.Sum(j => j.Cost)
                                                            }).ToList();

                    data = expensesByItemCategory.Select(ec => (double)(ec.Total)).ToArray();
                    totalExpenseSum = data.Sum();
                    labels = expensesByItemCategory.Select(ec => ec.ItemCategoryName).ToArray();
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
        void RandomizeData()
        {
            StateHasChanged();
        }

        void AddDataSize()
        {

        }

        void RemoveDataSize()
        {

        }
    }
}
