using CurrencyRatesService.Core.Models;
using CurrencyRatesService.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRatesService.Tests
{
    public class DatabaseTests
    {
        [Fact]
        public void CanInsertAndDeleteCurrencyRate()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<RatesDbContext>()
                .UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=RatesDb;Trusted_Connection=True;")
                .Options;

            using var context = new RatesDbContext(options);

            var testRate = new CurrencyRate
            {
                CurrencyCode = "TEST",
                Rate = 123.456m,
                Timestamp = DateTime.UtcNow
            };

            // Act - Insert
            //Adds the testRate object to the CurrencyRates table in memory—not yet saved to the database.
            context.CurrencyRates.Add(testRate);
            //Commits the change to the actual database.
            context.SaveChanges();


            //var inserted = context.CurrencyRates.FirstOrDefault(c => c.Id == testRate.Id);



            var inserted = (from rate in context.CurrencyRates
                            where rate.Id == testRate.Id
                            select rate).FirstOrDefault();


            // Assert - Verify Insert
            Assert.NotNull(inserted);
            Assert.Equal("TEST", inserted.CurrencyCode);

            // Act - Delete
            context.CurrencyRates.Remove(inserted);
            context.SaveChanges();

            // Assert - Verify Delete
            var deleted = context.CurrencyRates.FirstOrDefault(c => c.Id == testRate.Id);
            Assert.Null(deleted);
        }
    }
}
