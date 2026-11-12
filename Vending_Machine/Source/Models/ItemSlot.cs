using Source.Structures.SinglyLinkedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Vending_Machine.Source.Models
{
    public class ItemSlot
    {
        private ItemInfo? _info;  // Item을 품고 있음

        public int SlotID { get; init; }
        public string ItemName => _info?.Name ?? "\0";
        public int ItemPrice => _info?.Price ?? 0;
        public int ItemStock => _stock.Count;
        private SinglyLinkedList<int> _stock;
        public bool IsSoldOut => (_stock.Count == 0);
        public bool IsEmpty => (_info == null);

        public ItemSlot(int id, ItemInfo info, int count = 10)
        {
            SlotID = id;
            _info = info;
            _stock = new SinglyLinkedList<int>();

            AddStock(count);
        }

        public ItemSlot(int id)
        {
            SlotID = id;
            _info = null;
            _stock = new SinglyLinkedList<int>();
        }

        // 2. 음료 배정 함수를 따로 만들기
        public void AssignItem(ItemInfo info)
        {
            _info = info;
        }

        public void Rename(string name)
        {
            if (_info == null) throw new InvalidOperationException("배정된 음료가 없는 슬롯입니다.");

            _info.Rename(name);
        }

        public void UpdatePrice(int price)
        {
            if (_info == null)
                throw new InvalidOperationException("배정된 음료가 없는 슬롯입니다.");

            _info.UpdatePrice(price);
        }
        public void AddStock(int count = 1)
        {
            if (_info == null)
                throw new InvalidOperationException("배정된 음료가 없는 슬롯입니다.");
            ArgumentOutOfRangeException.ThrowIfNegative(count);


            for (int i = 0; i < count; i++)
            {
                _stock.AddLast(0);
            }
        }

        public void RemoveStock(int count = 1)
        {
            if (_info == null)
                throw new InvalidOperationException("배정된 음료가 없는 슬롯입니다.");
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            if (count > ItemStock)
                throw new InvalidOperationException("재고가 부족합니다.");

            for (int i = 0; i < count; i++)
            {
                _stock.RemoveFirst();
            }
        }
    }
}
