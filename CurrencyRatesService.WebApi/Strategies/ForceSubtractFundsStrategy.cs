using CurrencyRatesService.Core.Models;
using CurrencyRatesService.WebApi.Strategies;

namespace CurrencyRatesService.Core.Strategies
{
    public class ForceSubtractFundsStrategy : IWalletStrategy
    {
        public void Apply(Wallet wallet, decimal amount)
        {
            wallet.Balance -= amount;
        }
    }
}
