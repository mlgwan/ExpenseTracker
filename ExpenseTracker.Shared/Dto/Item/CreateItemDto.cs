using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.Shared.Dto.Item;

public record CreateItemDto(
    string Name, 
    Guid ItemCategoryId);
