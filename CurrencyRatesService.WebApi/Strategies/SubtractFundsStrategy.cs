using CurrencyRatesService.Core.Models;
using CurrencyRatesService.WebApi.Strategies;

namespace CurrencyRatesService.Core.Strategies
{
    public class SubtractFundsStrategy : IWalletStrategy
    {
        public void Apply(Wallet wallet, decimal amount)
        {
            if (wallet.Balance < amount)
                throw new InvalidOperationException("Insufficient funds.");

            wallet.Balance -= amount;
        }
    }
}
