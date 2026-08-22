using ExpenseTracker.Frontend.UI.Services;
using ExpenseTracker.Shared.Dto.Item;
using ExpenseTracker.Shared.Dto.ItemCategory;
using ExpenseTracker.Shared.Utils;
using ExpenseTracker.Shared.Validations;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;

namespace ExpenseTracker.Frontend.UI.Components;

public partial class ScanImageModal
{
    private const string ImageFormat = "image/jpeg";
    private const long MaxOriginalFileSize = 10 * 1024 * 1024;
    private const long MaxResizedFileSize = 5 * 1024 * 1024;

    [Inject]
    private IServiceProvider ServiceProvider { get; set; } = default!;

    private readonly List<ExpenseVm> _expenses = [];

    private DateTime _receiptDate;

    private string _image = string.Empty;
    private string _errorMessage = string.Empty;

    private bool _categoryModalVisible;

    // Resolved once: only ExpenseTracker.Frontend.Mobile registers this (see MauiProgram.cs).
    // Looked up via IServiceProvider rather than [Inject] directly so the web host -- which never
    // registers it -- doesn't hit a "required service missing" failure.
    private INativePhotoCaptureService? _nativePhotoCapture;
    private string? _nativeCaptureError;

    [Parameter]
    public List<ItemCategoryListDto> Categories { get; set; } = [];

    [Parameter]
    public List<ItemListDto> Items { get; set; } = [];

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

    protected override void OnInitialized()
    {
        _nativePhotoCapture = ServiceProvider.GetService<INativePhotoCaptureService>();
    }

    private async Task CaptureNativePhotoAsync()
    {
        _nativeCaptureError = null;
        try
        {
            var file = await _nativePhotoCapture!.CapturePhotoAsync();
            if (file is null)
                return; // user cancelled

            await ScanImage(new InputFileChangeEventArgs(new List<IBrowserFile> { file }));
        }
        catch (Exception ex)
        {
            _nativeCaptureError = $"Couldn't capture photo: {ex.Message}";
        }
    }

    private async Task HandleSubmitAsync()
    {
        if (_expenses.Any(x => x.ItemId is null))
        {
            _errorMessage = "Please assign categories to all new items first.";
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
        ResetModalData();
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

            if (receipt is null || receipt.Items.Count == 0)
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
        if (file is CameraBrowserFile or IPreResizedBrowserFile)
        {
            // Camera-sourced photos (web JS canvas capture, or a host's native capture) are
            // already resized before reaching here — RequestImageFileAsync doesn't support
            // custom IBrowserFile implementations, so skip it for them.
            await using var cameraStream = file.OpenReadStream(MaxResizedFileSize);
            using var cameraMemoryStream = new MemoryStream();
            await cameraStream.CopyToAsync(cameraMemoryStream);
            return cameraMemoryStream.ToArray();
        }
        var resized =
            await file.RequestImageFileAsync(
                ImageFormat,
                1000,
                1000);

        await using var stream = resized.OpenReadStream(MaxResizedFileSize);

        using var memoryStream = new MemoryStream();

        await stream.CopyToAsync(memoryStream);

        return memoryStream.ToArray();
    }

    private async Task<JsonNode?> UploadImageAsync(byte[] bytes)
    {
        using var content = new MultipartFormDataContent();

        var imageContent = new ByteArrayContent(bytes);

        imageContent.Headers.ContentType = new MediaTypeHeaderValue(ImageFormat);

        content.Add(
            imageContent,
            "file",
            "image.jpg");

        var response = await OcrService.GetOcrAsync(content);

        return response;
    }
    private void PopulateExpenses(
        OcrParser.ReceiptResult receipt)
    {
        _receiptDate =
        (receipt.Date != null) ?
            DateTime.Parse(receipt.Date.ToString()) :
            new DateTime();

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

        var existing = FindExistingItem(value);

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

        var existing = FindExistingItem(expense.ItemName);

        if (existing is not null)
        {
            expense.ItemId = existing.Id;
            return;
        }
        var itemId = await ItemService.CreateAsync(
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
        return Task.CompletedTask;
    }

    private Task OnCancelClick()
    {
        ResetModalData();
        return CancelAsync();
    }

    private void ResetModalData()
    {
        _expenses.Clear();
        _image = string.Empty;
        _errorMessage = string.Empty;
        _categoryModalVisible = false;
        _isProcessingImage = false;
    }
}
