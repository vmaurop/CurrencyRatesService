using CurrencyRatesService.Data.Context;
using CurrencyRatesService.Gateway.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Text;

namespace CurrencyRatesService.Worker.Jobs
{
    public class CurrencyRateUpdateJob : BackgroundService
    {
        private readonly ILogger<CurrencyRateUpdateJob> _logger;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IMemoryCache _cache;

        public CurrencyRateUpdateJob(ILogger<CurrencyRateUpdateJob> logger, IServiceScopeFactory scopeFactory, IMemoryCache cache)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
            _cache = cache;

        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("CurrencyRateUpdateJob started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation("Fetching latest currency rates...");

                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var gateway = scope.ServiceProvider.GetRequiredService<IEcbGateway>();
                        var db = scope.ServiceProvider.GetRequiredService<RatesDbContext>();

                        var rates = await gateway.GetLatestRatesAsync();

                        if (rates.Count == 0)
                        {
                            _logger.LogWarning("No rates received from ECB.");
                        }
                        else
                        {
                            var mergeSql = new StringBuilder();

                            mergeSql.AppendLine("MERGE INTO CurrencyRates AS Target");
                            mergeSql.AppendLine("USING (VALUES");

                            for (int i = 0; i < rates.Count; i++)
                            {
                                var rate = rates[i];
                                var line = $"('{rate.CurrencyCode}', {rate.Rate}, '{rate.Timestamp:yyyy-MM-dd HH:mm:ss.fff}')";

                                mergeSql.Append(line);

                                if (i < rates.Count - 1)
                                    mergeSql.AppendLine(",");
                                else
                                    mergeSql.AppendLine();
                            }

                            mergeSql.AppendLine(") AS Source (CurrencyCode, Rate, Timestamp)");
                            //If a row already exists with the same currency and the same timestamp → it's a match
                            //If no such row exists:

                            //It’s not matched

                            //So we insert a new row with that currency, rate, and timestamp
                            mergeSql.AppendLine("ON Target.CurrencyCode = Source.CurrencyCode AND Target.Timestamp = Source.Timestamp");
                            mergeSql.AppendLine("WHEN MATCHED THEN");
                            mergeSql.AppendLine("UPDATE SET Rate = Source.Rate");
                            mergeSql.AppendLine("WHEN NOT MATCHED THEN");
                            mergeSql.AppendLine("INSERT (CurrencyCode, Rate, Timestamp)");
                            mergeSql.AppendLine("VALUES (Source.CurrencyCode, Source.Rate, Source.Timestamp);");

                            await db.Database.ExecuteSqlRawAsync(mergeSql.ToString());
                            _logger.LogInformation("Currency rates merged into the database.");


                            // update the cashe
                            _cache.Set("CurrencyRates", rates, TimeSpan.FromMinutes(2));
                            _logger.LogInformation("Currency rates cached in memory.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while updating currency rates.");
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}
