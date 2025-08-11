using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.Shared.DTOs.Expense
{
    public record CreateExpenseDTO(Guid? ItemId, decimal Cost, DateTime Date);

}
