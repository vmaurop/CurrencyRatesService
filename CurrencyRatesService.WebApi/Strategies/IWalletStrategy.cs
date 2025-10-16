using CurrencyRatesService.Core.Models;

namespace CurrencyRatesService.WebApi.Strategies
{
    public interface IWalletStrategy
    {
        void Apply(Wallet wallet, decimal amount);
    }
}
