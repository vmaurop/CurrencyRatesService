using CurrencyRatesService.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRatesService.Tests
{
    public class RatesDbContextTests
    {

        //EntityFrameworkCore.InMemory
        [Fact]
        public void CanInsertCurrencyRateIntoDatabase()
        {
            // Step 1: Create in-memory options
            var options = new DbContextOptionsBuilder<RatesDbContext>()
                .UseInMemoryDatabase(databaseName: "TestRatesDb")
                .Options;

            // Step 2: Insert a CurrencyRate
            using (var context = new RatesDbContext(options))
            {
                var rate = new Core.Models.CurrencyRate
                {
                    CurrencyCode = "USD",
                    Rate = 1.0m,
                    Timestamp = DateTime.UtcNow
                };

                context.CurrencyRates.Add(rate);
                context.SaveChanges();
            }

            // Step 3: Verify it was saved
            using (var context = new RatesDbContext(options))
            {
                var savedRate = context.CurrencyRates.Single();
                Assert.Equal("USD", savedRate.CurrencyCode);
                Assert.Equal(1.0m, savedRate.Rate);
            }
        }
    }
}
