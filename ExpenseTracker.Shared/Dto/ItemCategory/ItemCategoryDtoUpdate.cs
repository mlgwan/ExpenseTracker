using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.Shared.Dto.ItemCategory
{
    public record ItemCategoryDtoUpdate(
        Guid Id,
       string Name);

}
