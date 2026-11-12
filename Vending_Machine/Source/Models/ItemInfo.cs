using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vending_Machine.Source.Models
{
    public class ItemInfo
    {
        public string Name { get; private set; }
        public int Price { get; private set; }

        public ItemInfo(string name, int price)
        {
            Name = name;
            Price = price;
        }
        public void Rename(string name)
        {
            ArgumentNullException.ThrowIfNullOrWhiteSpace(name);
            Name = name;
        }

        public void UpdatePrice(int price)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(price);
            Price = price;
        }
    }
}
