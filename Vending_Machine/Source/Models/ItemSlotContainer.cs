using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vending_Machine.Source.Models
{
    public class ItemSlotContainer
    {
        private Dictionary<int, ItemSlot> _slotsBySlotId;
        private Dictionary<string, int> _slotIdByName;
        private Dictionary<int, List<int>> _slotIdsByPrice;
        public bool IsSoldOut(int id) => _slotsBySlotId[id].IsSoldOut;
        public int SlotCount => _slotsBySlotId.Count;

        public bool IsSlotAssign(int id) => (!_slotsBySlotId[id].IsEmpty);

        public bool IsSlotSoldOut(int id) => _slotsBySlotId[id].IsSoldOut;

        public ItemSlotContainer(int slotCount)
        {
            _slotsBySlotId = new Dictionary<int, ItemSlot>();
            _slotIdByName = new Dictionary<string, int>();
            _slotIdsByPrice = new Dictionary<int, List<int>>();

            for (int i = 0; i < slotCount; i++)
            {
                _slotsBySlotId.Add(i, new ItemSlot(i));
            }

            RegisterProduct(0, "믹스커피", 200);
            RegisterProduct(1, "고급믹스", 300);
            RegisterProduct(2, "물", 450);
            RegisterProduct(3, "캔커피", 500);
            RegisterProduct(4, "이온음료", 550);
            RegisterProduct(5, "고급캔커피", 700);
            //RegisterProduct(6, "탄산음료", 750);
            RegisterProduct(7, "특화음료", 800);
        }   

        private void ThrowIfInvalidSlotId(int slotId)
        {
            if (!_slotsBySlotId.ContainsKey(slotId))
                throw new ArgumentOutOfRangeException(nameof(slotId), slotId, "유효하지 않은 슬롯 ID입니다.");
        }

        public string? GetNameById(int slotId)
        {
            ThrowIfInvalidSlotId(slotId);

            return _slotsBySlotId[slotId].ItemName;
        }

        public int? GetPriceById(int slotId)
        {
            ThrowIfInvalidSlotId(slotId);

            return _slotsBySlotId[slotId].ItemPrice;
        }

        public int GetStockById(int slotId)
        {
            ThrowIfInvalidSlotId(slotId);

            return _slotsBySlotId[slotId].ItemStock;
        }

        public void RestockProduct(int slotId, int amount = 1)
        {
            ThrowIfInvalidSlotId(slotId);
            _slotsBySlotId[slotId].AddStock(amount);
        }

        public void DecreaseStock(int slotId, int amount = 1)
        {
            ThrowIfInvalidSlotId(slotId);
            _slotsBySlotId[slotId].RemoveStock(amount);
        }

        public bool RegisterProduct(int slotId, string name, int price, int stock = 10)
        {
            ThrowIfInvalidSlotId(slotId);
            if (!_slotsBySlotId[slotId].IsEmpty) return false;

            _slotsBySlotId[slotId].AssignItem(new ItemInfo(name, price));

            RestockProduct(slotId, stock);
            _slotIdByName.Add(name, slotId);

            if (!_slotIdsByPrice.ContainsKey(price))
                _slotIdsByPrice[price] = new List<int>();
            _slotIdsByPrice[price].Add(slotId);

            return true;
        }

        public void Rename(int slotId, string newName)
        {
            ThrowIfInvalidSlotId(slotId);
            if (_slotsBySlotId[slotId].IsEmpty) return;

            string oldName = _slotsBySlotId[slotId].ItemName!;
            _slotIdByName.Remove(oldName);
            _slotIdByName.Add(newName, slotId);
            _slotsBySlotId[slotId].Rename(newName);
        }

        public void UpdatePrice(int slotId, int newPrice)
        {
            ThrowIfInvalidSlotId(slotId);
            if (_slotsBySlotId[slotId].IsEmpty) return;

            int oldPrice = _slotsBySlotId[slotId].ItemPrice;
            _slotIdsByPrice[oldPrice].Remove(slotId);
            if (_slotIdsByPrice[oldPrice].Count == 0)
                _slotIdsByPrice.Remove(oldPrice);

            if (!_slotIdsByPrice.ContainsKey(newPrice))
                _slotIdsByPrice[newPrice] = new List<int>();
            _slotIdsByPrice[newPrice].Add(slotId);

            _slotsBySlotId[slotId].UpdatePrice(newPrice);
        }

        public IEnumerable<ItemSlot> FindByPrice(int price)
        {
            if (!_slotIdsByPrice.TryGetValue(price, out List<int>? ids))
                return Enumerable.Empty<ItemSlot>();

            List<ItemSlot> result = new();
            foreach (int id in ids)
                result.Add(_slotsBySlotId[id]);
            return result;
        }
    }
}
