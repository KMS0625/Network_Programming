using System.Diagnostics;
using Vending_Machine.Source.Managers;
using Vending_Machine.Source.Models;

namespace Vending_Machine.Source.Service
{
    public class VendingService
    {
        private CashVaultManager _cashVaultManager;
        private DrinkManager _drinkManager;
        private PaymentSessionManager? _paymentSession;
        public int Balance => _paymentSession?.Balance ?? -1;
        public bool IsUsing => _paymentSession != null;
        public int ItemSlotCount => _drinkManager.SlotCount;

        public String GetDrinkName(int id) => _drinkManager.GetName(id);
        public int GetDrinkPrice(int id) => _drinkManager.GetPrice(id);
        public int GetDrinkStock(int id) => _drinkManager.GetStock(id);
        public bool IsSlotUsing(int id) => _drinkManager.IsSlotUsing(id);
        public bool IsSlotSoldOut(int id) => _drinkManager.IsSlotSoldOut(id);

        public VendingService(CashVaultManager cashVaultManager, DrinkManager drinkManagers)
        {
            _cashVaultManager = cashVaultManager;
            _drinkManager = drinkManagers;
        }

        private void StartSession()
        {
            _paymentSession?.Dispose();           // 혹시 살아있으면 정리
            _paymentSession = new PaymentSessionManager();
        }

        private void EndSession()
        {
            _paymentSession?.Dispose();
            _paymentSession = null;
        }

        public bool InsertCash(Denomination denom)
        {
            if (_paymentSession == null)
                StartSession();

            _cashVaultManager.Collect(denom);

            return _paymentSession!.TryInsertCash(denom);
        }

        public void ReturnChange()
        {
            if (_paymentSession == null)
                return;

            _cashVaultManager.Change(Balance);
            
            EndSession();
        }

        public void Purchase(int drinkIndex)
        {
            if (_paymentSession == null)
                return;

            int price = _drinkManager.GetPrice(drinkIndex);

            _drinkManager.SellDrink(drinkIndex);
            _paymentSession.Deduct(price);

            if (Balance == 0)
                EndSession();
        }

        public bool CanReturn(int id, out int requiredAdditional)
        {
            int price = _drinkManager.GetPrice(id);
            int difference = Balance - price;

            int priceRemaining = 0;
            required = 0;

            if ((difference) < 0) 
            { 
                return false;
            }

            if (_cashVaultManager.CanMakeChange(price, out priceRemaining))
                return true;

            required = priceRemaining;
            required = priceRemaining;
            return false;
        }

        public bool CanPurchase(int id, out int flag, out int required)
        {
            bool result = true;
            flag = 0;
            required = 0;

            if (!IsSlotUsing(id))
            {
                flag = 1;
                result = false;
            }
            else if (IsSlotSoldOut(id))
            {
                flag = 2;
                result = false;
            }
            else if (!CanReturn(id, out required))
            {
                result = false;
                if (required != 0)
                    flag = 3;
            }

            return result;
        }
    }
}
