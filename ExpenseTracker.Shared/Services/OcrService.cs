using ExpenseTracker.Shared.Dto.Expense;
using ExpenseTracker.Shared.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace ExpenseTracker.Shared.Services
{
    public class OcrService : IOcrService
    {
        private readonly HttpClient _httpClient;

        public OcrService(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("OcrEndpoint");
        }
        public async Task<JsonNode> GetOcrAsync(MultipartFormDataContent? image)
        {
            var response = await _httpClient.PostAsync( _httpClient.BaseAddress, image);

            response.EnsureSuccessStatusCode();

            var jsonNodes = await response.Content.ReadFromJsonAsync<JsonNode>();
            if (jsonNodes != null) {
                return jsonNodes;
            }
            else
            {
                throw new DataMisalignedException("OCR data could not be parsed to JsonNode");
            }
        }
    }
}
