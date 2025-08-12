using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.Shared.Dto.Expense;

public record ExpenseDtoRead(
    Guid Id,
    Guid? ItemId,
    decimal Cost,
    DateTime Date,
    string? ItemName);