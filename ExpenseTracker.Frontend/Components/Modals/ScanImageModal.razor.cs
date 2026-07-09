using ExpenseTracker.Frontend.ViewModels;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;

namespace ExpenseTracker.Frontend.Components
{
    public partial class ScanImageModal
    {
        // Visuals/UX
        [Parameter] public bool Visible { get; set; }
        [Parameter] public bool Saving { get; set; }
        [Parameter] public string Title { get; set; } = "Expense";
        [Parameter] public string SubmitLabel { get; set; } = "Save";

        // Data
        [Parameter] public IEnumerable<ItemListDto>? Items { get; set; }
        [Parameter] public ExpenseFormData? InitialValues { get; set; }

        // Events
        [Parameter] public EventCallback OnCancel { get; set; }
        [Parameter] public EventCallback<ExpenseFormData> OnSubmit { get; set; }

        private readonly string TitleId = $"scanImageModalTitle_{Guid.NewGuid():N}";

        private ExpenseVm _vm = new();
        private async Task HandleSubmitAsync()
        {
            var itemId = string.IsNullOrWhiteSpace(_vm.ItemIdString)
                ? (Guid?)null
                : Guid.Parse(_vm.ItemIdString);

            // Normalize to UTC so parents get consistent data
            var payload = new ExpenseFormData(
                ItemId: itemId,
                Cost: _vm.Cost,
                DateUtc: _vm.Date.ToUniversalTime()
            );

            await OnSubmit.InvokeAsync(payload);
        }
        private sealed class ExpenseVm
        {
            public string? ItemIdString { get; set; }
            [CurrencyAmount]
            public decimal Cost { get; set; } = 0.01m;
            public DateTime Date { get; set; }
        }
        private string Image = string.Empty;
        private string ErrorMessage = string.Empty;
        protected OcrParser.ReceiptResult? ReceiptResult;
        private const long MaxOriginalFileSize = 10 * 1024 * 1024; // 10 MB
        private const long MaxResizedFileSize = 5 * 1024 * 1024;   // 5 MB

        private static readonly HashSet<string> AllowedContentTypes =
        [
            "image/jpeg",
            "image/png",
            "image/webp",
            "image/bmp"
        ];
        public async Task ScanImage(InputFileChangeEventArgs e)
        {
            var file = e.File;

            // Validate content type
            if (!AllowedContentTypes.Contains(file.ContentType))
            {
                ErrorMessage = "Please select a JPEG, PNG, WebP or BMP image.";
                return;
            }

            // Reject obviously huge files immediately
            if (file.Size > MaxOriginalFileSize)
            {
                ErrorMessage = "The selected image is larger than 10 MB.";
                return;
            }

            const string outputFormat = "image/jpeg";

            // Resize in the browser
            var resizedImage = await file.RequestImageFileAsync(
                outputFormat,
                1000,
                1000);

            await using var stream = resizedImage.OpenReadStream(MaxResizedFileSize);
            await using var memoryStream = new MemoryStream();

            await stream.CopyToAsync(memoryStream);

            var bytes = memoryStream.ToArray();

            // Preview
            Image = $"data:{outputFormat};base64,{Convert.ToBase64String(bytes)}";

            // Upload
            using var content = new MultipartFormDataContent();

            var fileContent = new ByteArrayContent(bytes);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(outputFormat);

            content.Add(fileContent, "file", "image.jpg");

            var response = await Http.PostAsync(
                "https://projects.ccl97.com/paddleocr/ocr",
                content);

            response.EnsureSuccessStatusCode();

            var jsonNode = await response.Content.ReadFromJsonAsync<JsonNode>();
            if (jsonNode != null)
            {
                ReceiptResult = OcrParser.Parse(jsonNode);
            }
            StateHasChanged();
        }
        private async Task OnCancelClick() => await OnCancel.InvokeAsync();
    }
}