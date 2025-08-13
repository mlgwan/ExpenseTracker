using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.Shared.Utils
{
    public static class DateTimeExtensions
    {
        /// <summary>
        /// Ensures the DateTime is tagged/stored as UTC without unintended shifts.
        /// Local times are converted to UTC.
        /// Unspecified times are assumed to already be UTC.
        /// </summary>
        public static DateTime ToUtcSafe(this DateTime dt) =>
            dt.Kind switch
            {
                DateTimeKind.Utc => dt,
                DateTimeKind.Local => dt.ToUniversalTime(),
                DateTimeKind.Unspecified => DateTime.SpecifyKind(dt, DateTimeKind.Utc),
                _ => dt
            };
    }
}
