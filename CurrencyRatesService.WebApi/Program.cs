using CurrencyRatesService.Data.Context;
using CurrencyRatesService.Gateway;
using CurrencyRatesService.Gateway.Config;
using CurrencyRatesService.Gateway.Interfaces;
using CurrencyRatesService.WebApi.Services;
using CurrencyRatesService.Worker.Jobs;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<RatesDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("RatesDb")));


// Register the background job
builder.Services.AddHostedService<CurrencyRateUpdateJob>();
// Register ECB gateway
builder.Services.AddScoped<IEcbGateway, CurrencyRatesService.Gateway.EcbGateway>();

// Register CurrencyRateService
builder.Services.AddScoped<CurrencyRateService>();

//cashe service
builder.Services.AddMemoryCache(); //This enables caching
builder.Services.AddHttpClient<IEcbGateway, EcbGateway>(); ; // Register your service



builder.Services.Configure<EcbSettings>(
    builder.Configuration.GetSection("EcbSettings"));



//per controller rate limiting ( can be applied globally as well)
builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("PerIpPolicy", context =>
    {
        var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(ipAddress, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromSeconds(60),
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit = 0
        });
    });
});





var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRateLimiter();


app.MapControllers();
app.Run();

public partial class Program { }

