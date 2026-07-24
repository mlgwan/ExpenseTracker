using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace ExpenseTracker.Shared.Services.Interfaces
{
    public interface IOcrService
    {
        Task<JsonNode> GetOcrAsync(MultipartFormDataContent? image);
    }
}
