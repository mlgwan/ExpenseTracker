using ExpenseTracker.Frontend.Services.Interfaces;
using ExpenseTracker.Frontend.ViewModels;
using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Dto.ItemCategory;
using ExpenseTracker.Shared.Utils;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;

namespace ExpenseTracker.Frontend.Components;

public partial class ScanImageModal
{
    private const string OcrEndpoint = "https://projects.ccl97.com/paddleocr/ocr";
    private const string ImageFormat = "image/jpeg";
    private const long MaxOriginalFileSize = 10 * 1024 * 1024;
    private const long MaxResizedFileSize = 5 * 1024 * 1024;

    private readonly List<ExpenseVm> _expenses = [];

    private DateTime _receiptDate;

    private string _image = string.Empty;
    private string _errorMessage = string.Empty;

    private bool _categoryModalVisible;
    private ExpenseVm? _categoryExpense;


    [Parameter]
    public bool Visible { get; set; }

    [Parameter]
    public bool Saving { get; set; }

    [Parameter]
    public string Title { get; set; } = "Expense";

    [Parameter]
    public string SubmitLabel { get; set; } = "Save";


    [Parameter]
    public List<ItemCategoryListDto> Categories { get; set; } = [];

    [Parameter]
    public List<ItemListDto> Items { get; set; } = [];


    [Parameter]
    public EventCallback OnCancel { get; set; }

    [Parameter]
    public EventCallback<List<ExpenseFormData>> OnSubmit { get; set; }

    private bool _isProcessingImage = false;

    private sealed class ExpenseVm
    {
        public Guid? ItemId { get; set; }

        public string ItemName { get; set; } = string.Empty;

        public Guid? CategoryId { get; set; }

        public bool IsExistingItem => ItemId.HasValue;

        [CurrencyAmount]
        public decimal Cost { get; set; }
    }



    private async Task HandleSubmitAsync()
    {
        if (_expenses.Any(x => x.ItemId is null))
        {
            _errorMessage =
                "Please assign categories to all new items first.";

            return;
        }


        var expenses = _expenses
            .Select(expense =>
                new ExpenseFormData(
                    ItemId: expense.ItemId!.Value,
                    Cost: expense.Cost,
                    DateUtc: _receiptDate))
            .ToList();


        await OnSubmit.InvokeAsync(expenses);
    }



    private async Task ScanImage(InputFileChangeEventArgs e)
    {
        var file = e.File;

        if (file.Size > MaxOriginalFileSize)
        {
            _errorMessage = "Image is too large.";
            return;
        }

        _isProcessingImage = true;
        _errorMessage = string.Empty;

        try
        {
            var bytes = await ResizeImageAsync(file);

            _image =
                $"data:{ImageFormat};base64,{Convert.ToBase64String(bytes)}";


            var json = await UploadImageAsync(bytes);

            if (json is null)
                return;


            var receipt = OcrParser.Parse(json);

            if (receipt is null)
                return;


            PopulateExpenses(receipt);
        }
        finally
        {
            _isProcessingImage = false;
        }
    }



    private async Task<byte[]> ResizeImageAsync(IBrowserFile file)
    {
        var resized =
            await file.RequestImageFileAsync(
                ImageFormat,
                1000,
                1000);


        await using var stream =
            resized.OpenReadStream(MaxResizedFileSize);


        using var memoryStream = new MemoryStream();

        await stream.CopyToAsync(memoryStream);

        return memoryStream.ToArray();
    }



    private async Task<JsonNode?> UploadImageAsync(byte[] bytes)
    {
        using var content = new MultipartFormDataContent();


        var imageContent =
            new ByteArrayContent(bytes);


        imageContent.Headers.ContentType =
            new MediaTypeHeaderValue(ImageFormat);


        content.Add(
            imageContent,
            "file",
            "image.jpg");

        var response =
            await Http.PostAsync(
                OcrEndpoint,
                content);

        response.EnsureSuccessStatusCode();


        return await response.Content
            .ReadFromJsonAsync<JsonNode>();
    }



    private void PopulateExpenses(
        OcrParser.ReceiptResult receipt)
    {
        _receiptDate =
            DateTime.Parse(receipt.Date.ToString());


        _expenses.Clear();


        foreach (var receiptItem in receipt.Items)
        {
            var existingItem =
                FindExistingItem(receiptItem.Name);


            _expenses.Add(new ExpenseVm
            {
                ItemId = existingItem?.Id,
                ItemName = existingItem?.Name ?? receiptItem.Name,
                Cost = receiptItem.Price
            });
        }
    }



    private ItemListDto? FindExistingItem(string name)
    {
        return Items.FirstOrDefault(item =>
            item.Name.Equals(
                name,
                StringComparison.OrdinalIgnoreCase));
    }



    private void ItemNameChanged(
        ExpenseVm expense,
        string value)
    {
        expense.ItemName = value;

        var existing =
            FindExistingItem(value);

        expense.ItemId = existing?.Id;
    }



    private async Task CategoryChanged(
        ExpenseVm expense,
        Guid? categoryId)
    {
        expense.CategoryId = categoryId;

        await CreateItemAsync(expense);
    }



    private async Task CreateItemAsync(
        ExpenseVm expense)
    {
        if (expense.ItemId.HasValue ||
            expense.CategoryId is null ||
            string.IsNullOrWhiteSpace(expense.ItemName))
        {
            return;
        }


        var existing =
            FindExistingItem(expense.ItemName);


        if (existing is not null)
        {
            expense.ItemId = existing.Id;
            return;
        }


        var itemId =
            await ItemService.CreateAsync(
                new ItemDtoCreate(
                    expense.ItemName.Trim(),
                    expense.CategoryId.Value));


        Items.Add(new ItemListDto
        {
            Id = itemId,
            Name = expense.ItemName.Trim()
        });


        expense.ItemId = itemId;
    }



    private void AddExpense()
    {
        _expenses.Add(new ExpenseVm
        {
            Cost = 0.01m
        });
    }



    private void RemoveExpense(ExpenseVm expense)
    {
        _expenses.Remove(expense);
    }



    private void OpenCategoryModal(
        ExpenseVm expense)
    {
        _categoryExpense = expense;
        _categoryModalVisible = true;
    }



    private async Task HandleCreateItemCategoryAsync(
        ItemCategoryFormData data)
    {
        Saving = true;

        try
        {
            await ItemCategoryService.CreateAsync(
                new ItemCategoryDtoCreate(data.Name));


            await RefreshCategoriesAsync();

            _categoryModalVisible = false;
        }
        finally
        {
            Saving = false;
        }
    }



    private async Task RefreshCategoriesAsync()
    {
        var categories =
            await ItemCategoryService.GetAllAsync();


        Categories =
            categories
                .Select(category =>
                    new ItemCategoryListDto
                    {
                        Id = category.Id,
                        Name = category.Name
                    })
                .OrderBy(category => category.Name)
                .ToList();
    }



    private Task CloseCategoryModal()
    {
        _categoryModalVisible = false;
        _categoryExpense = null;

        return Task.CompletedTask;
    }

    private Task OnCancelClick()
        => OnCancel.InvokeAsync();
}