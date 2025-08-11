using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.Shared.DTOs.Item
{
    public record CreateItemDTO(string Name, Guid ItemCategoryId);

}
