using CurrencyRatesService.Core.Models;
using CurrencyRatesService.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace CurrencyRatesService.WebApi.Services
{
    public class CurrencyRateService
    {
        //_cache: the in-memory cache used to store and retrieve currency rates
        // storing data in memory for fast access
        private readonly IMemoryCache _cache;
        //_db: your Entity Framework database context, used to query the CurrencyRates table
        private readonly RatesDbContext _db;

        public CurrencyRateService(IMemoryCache cache, RatesDbContext db)
        {
            _cache = cache;
            _db = db;
        }

        public async Task<List<CurrencyRate>> GetRatesAsync()
        {
            if (_cache.TryGetValue("CurrencyRates", out List<CurrencyRate> cachedRates))
            {
                return cachedRates;
            }

            var rates = await _db.CurrencyRates.ToListAsync();
            //Store these currency rates in memory, and automatically remove them after 2 minutes if no one updates them
            _cache.Set("CurrencyRates", rates, TimeSpan.FromMinutes(2));
            return rates;
        }
    }
}
