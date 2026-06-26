using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.DataTransfer
{
    internal class ExcelRow
    {
        public DateTime date { get; set; }
        public List<string> Items {get; set;}
        public Dictionary<string, decimal> ItemsWithCost {get; set;}

        public void MapCostsToItems(List<string> itemEntries, List<decimal> costEntries)
        {
            ItemsWithCost = new Dictionary<string, decimal>();
            for (int i = 0; i < itemEntries.Count; i++) {
                if (costEntries[i] != 0)
                {
                    ItemsWithCost.Add(itemEntries[i], costEntries[i]);
                }
            }

            Items = ItemsWithCost.Keys.ToList<string>();
        }
    }
}
