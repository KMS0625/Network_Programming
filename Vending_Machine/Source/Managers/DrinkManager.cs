using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vending_Machine.Source.Models;

namespace Vending_Machine.Source.Managers
{
    public class DrinkManager
    {
        private ItemSlotContainer _slotContainer;
        public int SlotCount => _slotContainer.SlotCount;

        public DrinkManager()
        {
            _slotContainer = new ItemSlotContainer(8);
        }

        public void RestockDrink(int id, int amount = 1) => _slotContainer.RestockProduct(id, amount);
        public void SellDrink(int id)
        {
            if (_slotContainer.IsSoldOut(id))
                throw new InvalidOperationException("품절된 음료입니다.");
            _slotContainer.DecreaseStock(id);
        }

        public bool IsSoldOut(int id) => _slotContainer.IsSoldOut(id);

        public bool RegisterDrink(int id, string name, int price, int stock = 10)  => _slotContainer.RegisterProduct(id, name, price, stock);  
        public void RenameDrink(int id, string newName) => _slotContainer.Rename(id, newName);
        public void UpdateDrinkPrice(int id, int newPrice) => _slotContainer.UpdatePrice(id, newPrice);
        public int GetStock(int id) => _slotContainer.GetStockById(id);      // 재고 수량
        public string GetName(int id) => _slotContainer.GetNameById(id)!;    // 이름
        public int GetPrice(int id) => _slotContainer.GetPriceById(id)!.Value;       // 가격

        public bool IsSlotUsing(int id) => _slotContainer.IsSlotAssign(id);
        public bool IsSlotSoldOut(int id) => _slotContainer.IsSlotSoldOut(id);
    }
}
