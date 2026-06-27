using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.DataTransfer.Utils
{
    internal static class HelperMethods
    {
        public static T GetRequiredSetting<T>(string key, IConfiguration config)
        {
            var value = Environment.GetEnvironmentVariable(key)
                ?? config[key]
                ?? throw new InvalidOperationException($"{key} must be configured.");

            return (T)Convert.ChangeType(value, typeof(T));
        }
    }
}
