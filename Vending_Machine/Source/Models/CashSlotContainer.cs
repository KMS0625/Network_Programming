namespace Vending_Machine.Source.Models
{
    internal class CashSlotContainer
    {
        private Dictionary<Denomination, CoinSlot> _coinSlots;
        public int SlotCount => _coinSlots.Count;

        public int Amount => _coinSlots.Sum(x => x.Value.Count * (int)x.Key);

        public CashSlotContainer()
        {
            _coinSlots = new Dictionary<Denomination, CoinSlot>();
            _coinSlots.Add(Denomination.Won10, new CoinSlot(0));
            _coinSlots.Add(Denomination.Won50, new CoinSlot(0));
            _coinSlots.Add(Denomination.Won100, new CoinSlot(0));
            _coinSlots.Add(Denomination.Won500, new CoinSlot(0));
            _coinSlots.Add(Denomination.Won1000, new CoinSlot(0));
        }
        
        //public CashSlotContainer() : this(new Dictionary<Denomination, int>()) { }

        //public CashSlotContainer(Dictionary<Denomination, int> initialCounts)
        //{
        //    _coinSlots = Enum.GetValues<Denomination>()
        //                     .ToDictionary(unit => unit, unit => new CoinSlot(initialCounts.GetValueOrDefault(unit, 2)));
        //}

        public Dictionary<Denomination, int> ToSnapshot() => _coinSlots.ToDictionary(x => x.Key, x => x.Value.Count);

        public int GetCount(Denomination unit) => _coinSlots[unit].Count;

        public int GetAmount(Denomination unit) => (_coinSlots[unit].Count)*((int)unit);

        public void InsertCash(Denomination unit, int amount = 1) => _coinSlots[unit].Restock(amount);
        
        public void DispenseCash(Denomination unit, int amount = 1) => _coinSlots[unit].Dispense(amount);
    }
}
