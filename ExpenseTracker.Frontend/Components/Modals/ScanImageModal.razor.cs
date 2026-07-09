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
        [Parameter] public EventCallback<List<ExpenseFormData>> OnSubmit { get; set; }

        private readonly string TitleId = $"scanImageModalTitle_{Guid.NewGuid():N}";
        
        private List<ExpenseVm> _expenses = [];
        private DateTime _receiptDate;
        private async Task HandleSubmitAsync()
        {
            var payload = new List<ExpenseFormData>();
            foreach (var expense in _expenses)
            {
                // Normalize to UTC so parents get consistent data
                payload.Add( new ExpenseFormData(
                    ItemId: expense.ItemId,
                    Cost: expense.Cost,
                    DateUtc: _receiptDate
                ));
            }


            await OnSubmit.InvokeAsync(payload);
        }
        private sealed class ExpenseVm
        {
            public Guid? ItemId { get; set; }

            // Used when the OCR item doesn't already exist.
            public string ItemName { get; set; } = string.Empty;

            [CurrencyAmount]
            public decimal Cost { get; set; }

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
                if (ReceiptResult != null)
                {
                    _receiptDate = DateTime.Parse(ReceiptResult.Date.ToString());
                    _expenses = ReceiptResult.Items
                        .Select(result =>
                        {
                            var existingItem = Items?
                                .FirstOrDefault(i =>
                                    string.Equals(i.Name,
                                                  result.Name,
                                                  StringComparison.OrdinalIgnoreCase));

                            return new ExpenseVm
                            {
                                ItemId = existingItem?.Id,
                                ItemName = existingItem?.Name ?? result.Name,
                                Cost = result.Price,
                                Date = DateTime.Parse(ReceiptResult.Date.ToString())
                            };
                        })
                        .ToList();
                }

            }
            StateHasChanged();
        }
        private async Task OnCancelClick() => await OnCancel.InvokeAsync();
        private void AddExpense()
        {
            _expenses.Add(new ExpenseVm
            {
                ItemName = "",
                ItemId = null,
                Cost = 0.01m,
                Date = _receiptDate
            });
        }
        private void RemoveExpense(ExpenseVm vm)
        {
            _expenses.Remove(vm);
        }
    }
}