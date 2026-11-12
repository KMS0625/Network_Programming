using System.CodeDom;
using System.Diagnostics;
using System.Threading.Channels;
using Vending_Machine.Source.Models;
using Vending_Machine.Source.Service;

namespace Vending_Machine.Source.Managers
{
    public class CashVaultManager
    {
        private CashSlotContainer _cashVault;

        public int TotalBalance => _cashVault.Amount;

        public CashVaultManager() 
        {
            // 나중에는 파일 읽어오는 과정을 거칠 것
            _cashVault = new CashSlotContainer();

            Debug.WriteLine($"{Denomination.Won10}이 {_cashVault.GetCount(Denomination.Won100)} 있음");
            Debug.WriteLine($"{Denomination.Won50}이 {_cashVault.GetCount(Denomination.Won50)} 있음");
            Debug.WriteLine($"{Denomination.Won100}이 {_cashVault.GetCount(Denomination.Won100)} 있음");
            Debug.WriteLine($"{Denomination.Won500}이 {_cashVault.GetCount(Denomination.Won500)} 있음");
            Debug.WriteLine($"{Denomination.Won1000}이 {_cashVault.GetCount(Denomination.Won1000)} 있음");
        }

        private Dictionary<Denomination, int>? Calculate(int amount, out int remaining)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(amount);

            Dictionary<Denomination, int> changes = new Dictionary<Denomination, int>();
            remaining = amount;

            foreach (Denomination denom in Enum.GetValues<Denomination>().Reverse())
            {
                if (remaining == 0) break;

                int denomValue = (int)denom;
                int required = (remaining / denomValue);
                int had = _cashVault.GetCount(denom);

                Debug.WriteLine($"denom : {denomValue} | {required} : {had}");
                int available = Math.Min(had, required);

                //if (denomValue == 100) Debug.WriteLine($"available : {available}");
                //if (denomValue == 100) Debug.WriteLine($"denomValue : {denomValue}");

                remaining -= (available * denomValue);

                //if (denomValue == 100) Debug.WriteLine($"available * denomValue : {available * denomValue}");

                Debug.WriteLine($"denom : {denomValue} | remaining : {remaining}");

                changes.Add(denom, available);
            }

            return remaining == 0 ? changes : null; 
        }

        public void Collect(Denomination denom, int count = 1)
        {
            _cashVault.InsertCash(denom, count);
        }

        public bool CanMakeChange(int amount, out int remaining)
        {
            return (Calculate(amount, out remaining) != null); 
        }

        public Dictionary<Denomination, int> Change(int amount)
        {
            Dictionary<Denomination, int> changes = Calculate(amount, out _)!;
            if (changes == null)
                throw new InvalidOperationException(nameof(amount) + "잔돈 부족");

            foreach (var (unit, count) in changes)
                _cashVault.DispenseCash(unit, count);

            return changes;
        }
    }
}
