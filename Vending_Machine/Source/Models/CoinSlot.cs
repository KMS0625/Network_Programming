using Source.Structures.LinkedStack;

namespace Vending_Machine.Source.Models
{
    internal class CoinSlot
    {
        public int Count { get; private set; }
        public CoinSlot(int count = 10)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            Count = count;
        }

        public void Restock(int amount)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(amount);

            Count += amount;
        }

        public void Dispense(int amount)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(amount);
            if (amount > Count)
                throw new InvalidOperationException("재고가 부족합니다.");

            Count -= amount;
        }
    }
}
