using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.Shared.Dto.Item;

public record ItemDtoUpdate(
    Guid Id,
    string Name, 
    Guid ItemCategoryId);
