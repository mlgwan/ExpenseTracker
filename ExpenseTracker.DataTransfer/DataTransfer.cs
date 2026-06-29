using ExpenseTracker.DataTransfer.Utils;
using ExpenseTracker.Frontend.Services.Interfaces;
using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Dto.ItemCategory;
using Microsoft.Extensions.Configuration;

namespace ExpenseTracker.DataTransfer
{
    internal class DataTransfer
    {
        private readonly IItemService _itemService;
        private readonly IItemCategoryService _categoryService;
        private readonly IExpenseService _expenseService;

        public DataTransfer(IItemService itemService, IItemCategoryService categoryService, IExpenseService expenseService)
        {
            _itemService = itemService;
            _categoryService = categoryService;
            _expenseService = expenseService;
        }
        public async Task TransferData(IConfiguration configuration)
        {
            var itemsDatabase = await _itemService.GetAllAsync() as List<ItemDtoRead> ?? [];
            var categoriesDatabase = await _categoryService.GetAllAsync() as List<ItemCategoryDtoRead> ?? [];
            

            var excelFilePath = HelperMethods.GetRequiredSetting<string>("ExcelFilePath", configuration);

            var excelReader = new ExcelReader(configuration);

            var excelRows = excelReader.GetRows(excelFilePath);            

            foreach (var excelRow in excelRows)
            {
                foreach (var excelExpense in excelRow.ExcelExpenses)
                {
                    // Add missing ItemCategories
                    if (!categoriesDatabase.Any(category => category.Name == excelExpense.Category))
                    {
                        await _categoryService.CreateAsync(new ItemCategoryDtoCreate(excelExpense.Category));
                        categoriesDatabase.Add(new ItemCategoryDtoRead(
                            Id: new Guid(), // Since we don't really use this GUID we can save an API call here
                            Name: excelExpense.Item
                        )); 
                    }

                    // Add missing Items
                    if (!itemsDatabase.Any(item => item.Name == excelExpense.Item))
                    {
                        var categoryId = categoriesDatabase.First(category => category.Name == excelExpense.Category).Id;
                        await _itemService.CreateAsync(new ItemDtoCreate(excelExpense.Item, categoryId));
                        itemsDatabase = await _itemService.GetAllAsync() as List<ItemDtoRead> ?? [];
                    }

                    // Create new expense
                    var dto = new ExpenseDtoCreate(
                        ItemId: itemsDatabase.First(item => item.Name == excelExpense.Item).Id,
                        Cost: excelExpense.Cost,
                        Date: excelRow.Date
                    );

                    await _expenseService.CreateAsync(dto);

                }
            }
        }
    }
}
