using CurrencyRatesService.Core.Models;
using CurrencyRatesService.Core.Strategies;

namespace CurrencyRatesService.Tests
{
    public class WalletStrategyTests
    {
        [Fact]
        public void AddFundsStrategy_AddsFundsCorrectly()
        {
            var wallet = new Wallet { Balance = 100m };
            var strategy = new AddFundsStrategy();

            strategy.Apply(wallet, 50m);

            Assert.Equal(150m, wallet.Balance);
        }

        [Fact]
        public void SubtractFundsStrategy_SubtractsFunds_WhenSufficientBalance()
        {
            var wallet = new Wallet { Balance = 100m };
            var strategy = new SubtractFundsStrategy();

            strategy.Apply(wallet, 40m);

            Assert.Equal(60m, wallet.Balance);
        }

        [Fact]
        public void SubtractFundsStrategy_Throws_WhenInsufficientBalance()
        {
            var wallet = new Wallet { Balance = 30m };
            var strategy = new SubtractFundsStrategy();

            Assert.Throws<InvalidOperationException>(() => strategy.Apply(wallet, 50m));
        }

        [Fact]
        public void ForceSubtractFundsStrategy_AllowsNegativeBalance()
        {
            var wallet = new Wallet { Balance = 20m };
            var strategy = new ForceSubtractFundsStrategy();

            strategy.Apply(wallet, 50m);

            Assert.Equal(-30m, wallet.Balance);
        }

    }
}
