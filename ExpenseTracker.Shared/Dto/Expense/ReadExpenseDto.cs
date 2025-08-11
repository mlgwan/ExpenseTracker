using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.Shared.Dto.Expense;

public record ReadExpenseDto(
    Guid Id,
    decimal Cost,
    DateTime Date,
    Guid? ItemId,
    string? ItemName);
