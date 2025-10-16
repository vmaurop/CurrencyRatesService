using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CurrencyRatesService.Data.Context
{

    //EF Core needs help finding your DbContext when it’s not in the startup project
    public class RatesDbContextFactory : IDesignTimeDbContextFactory<RatesDbContext>
    {
        public RatesDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<RatesDbContext>();
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=RatesDb;Trusted_Connection=True;");

            return new RatesDbContext(optionsBuilder.Options);
        }

    }

}
