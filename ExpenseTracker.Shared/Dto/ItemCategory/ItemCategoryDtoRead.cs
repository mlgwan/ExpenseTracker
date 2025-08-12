using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.Shared.Dto.ItemCategory
{
    public record ItemCategoryDtoRead(
        Guid Id,
       string Name);

}
