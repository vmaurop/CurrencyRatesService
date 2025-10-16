using CurrencyRatesService.Core.Models;
using Microsoft.EntityFrameworkCore;


namespace CurrencyRatesService.Data.Context
{
    public class RatesDbContext : DbContext
    {
        public RatesDbContext(DbContextOptions<RatesDbContext> options) : base(options) { }

        public DbSet<CurrencyRate> CurrencyRates { get; set; }

        public DbSet<Wallet> Wallets { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure decimal precision for Rate property
            modelBuilder.Entity<CurrencyRate>()
                .Property(c => c.Rate)
                .HasPrecision(18, 6); // or (18, 4) depending on your needs


            // Configure decimal precision for Balance property
            modelBuilder.Entity<Wallet>()
                .Property(w => w.Balance)
                .HasPrecision(18, 4); // 4 decimal places is typical for currency
        }

    }

}
