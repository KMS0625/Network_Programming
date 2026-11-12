using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vending_Machine.Source.Models;

namespace Vending_Machine.Source.Managers
{
    public class PaymentSessionManager : IDisposable
    {
        private int _billTotal;
        public int Balance { get; private set; }
        public bool _disposed;

        public PaymentSessionManager()
        {
            _disposed = false;
            _billTotal = 0;
            Balance = 0;
        }

        private bool IsBill(Denomination denom)
        {
            int denomValue = (int)denom;

            return (denomValue >= 1000);
        }

        public void Deduct(int amount)
        {
            if (amount < 0)
                ArgumentOutOfRangeException.ThrowIfNegative(amount);

            if (amount > Balance)
                ArgumentOutOfRangeException.ThrowIfGreaterThan(amount, Balance);

            Balance -= amount;
            _billTotal = Math.Max(0, _billTotal - amount);
        }

        public bool TryInsertCash(Denomination denom)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            int denomValue = (int)denom;
            int projectedBalance = Balance + denomValue;

            if (7000 < projectedBalance)
                return false;

            if (IsBill(denom))
            {
                if (_billTotal >= 5000)
                    return false;
                _billTotal += denomValue;
            }

            Balance += denomValue;
            return true;
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _billTotal = 0;
            Balance = 0;

            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}
