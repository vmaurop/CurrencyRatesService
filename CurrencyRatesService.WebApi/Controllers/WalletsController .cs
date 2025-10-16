using CurrencyRatesService.Core.Helpers;
using CurrencyRatesService.Core.Models;
using CurrencyRatesService.Core.Strategies;
using CurrencyRatesService.Data.Context;
using CurrencyRatesService.Gateway.Interfaces;
using CurrencyRatesService.WebApi.Strategies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRatesService.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalletsController : ControllerBase
    {
        private readonly RatesDbContext _db;

        private readonly IEcbGateway _ecbGateway;

        public WalletsController(RatesDbContext db, IEcbGateway ecbGateway)
        {
            _db = db;
            _ecbGateway = ecbGateway;
        }

        // POST /api/wallets
        [EnableRateLimiting("PerIpPolicy")]
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdateWallet([FromBody] Wallet wallet)
        {
            // input should be currencyISO code
            try
            {
                wallet.CurrencyCode = CurrencyUtils.Parse(wallet.CurrencyCode);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }

            // if already exists, update balance , otherwise create new

            var existing = await _db.Wallets
                .FirstOrDefaultAsync(w => w.UserId == wallet.UserId && w.CurrencyCode == wallet.CurrencyCode);

            if (existing == null)
            {
                _db.Wallets.Add(wallet);
                await _db.SaveChangesAsync();
                return Ok(wallet);
            }

            existing.Balance = wallet.Balance;
            await _db.SaveChangesAsync();
            return Ok(existing);
        }

        // GET /api/wallets/{userId}
        [EnableRateLimiting("PerIpPolicy")]
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetWalletsForUser(string userId)
        {
            var wallets = await _db.Wallets
                .Where(w => w.UserId == userId)
                .ToListAsync();

            return Ok(wallets);
        }

        // GET /api/wallets/{walletId}?currency={currency}
        [EnableRateLimiting("PerIpPolicy")]
        [HttpGet("balance/{walletId}")]
        public async Task<IActionResult> GetWalletBalance(long walletId, [FromQuery] string currency)
        {
            try
            {
                currency = CurrencyUtils.Parse(currency);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }


            var wallet = await _db.Wallets.FindAsync(walletId);
            if (wallet == null) return NotFound();

            decimal balance = wallet.Balance;
            string originalCurrency = wallet.CurrencyCode;

            if (!string.IsNullOrEmpty(currency) && currency != originalCurrency)
            {
                balance = await ConvertCurrency(balance, originalCurrency, currency);
            }

            return Ok(new
            {
                WalletId = wallet.Id,
                UserId = wallet.UserId,
                OriginalCurrency = originalCurrency,
                RequestedCurrency = currency ?? originalCurrency,
                Balance = balance
            });
        }

        // POST /api/wallets/{walletId}/adjustbalance?amount={amount}&currency={currency}&strategy={strategy}
        [HttpPost("{walletId}/adjustbalance")]
        [EnableRateLimiting("PerIpPolicy")]
        public async Task<IActionResult> AdjustBalance(long walletId, [FromQuery] decimal amount, [FromQuery] string currency, [FromQuery] string strategy)
        {

            string Currency = CurrencyUtils.Parse(currency).ToString();

            //The amount parameter must always be a positive number
            if (amount <= 0)
                return BadRequest("Amount must be a positive number.");

            if (string.IsNullOrWhiteSpace(strategy))
                return BadRequest("Strategy must be provided.");

            var wallet = await _db.Wallets.FindAsync(walletId);
            if (wallet == null)
                return NotFound($"Wallet with ID {walletId} not found.");

            decimal adjustedAmount = amount;

            if (!string.Equals(Currency, wallet.CurrencyCode, StringComparison.OrdinalIgnoreCase))
            {
                adjustedAmount = await ConvertCurrency(amount, Currency, wallet.CurrencyCode);
            }


            //Supported strategies
            IWalletStrategy strategyHandler = strategy.ToLower() switch
            {
                "add" => new AddFundsStrategy(),
                "subtract" => new SubtractFundsStrategy(),
                "forcesubtract" => new ForceSubtractFundsStrategy(),
                _ => throw new ArgumentException("Invalid strategy. Use 'add', 'subtract', or 'forcesubtract'.")
            };




            strategyHandler.Apply(wallet, adjustedAmount);


            await _db.SaveChangesAsync();
            return Ok(new { wallet.Id, wallet.Balance });
        }


        private async Task<decimal> ConvertCurrency(decimal amount, string fromCurrency, string toCurrency)
        {
            if (fromCurrency == toCurrency) return amount;

            var rates = await _ecbGateway.GetLatestRatesAsync();

            // ECB uses EUR as base
            if (fromCurrency == "EUR")
            {
                var toRate = rates.FirstOrDefault(r => r.CurrencyCode == toCurrency)?.Rate;
                if (toRate == null) throw new Exception($"Rate for {toCurrency} not found.");
                return amount * toRate.Value;
            }

            if (toCurrency == "EUR")
            {
                var fromRate = rates.FirstOrDefault(r => r.CurrencyCode == fromCurrency)?.Rate;
                if (fromRate == null) throw new Exception($"Rate for {fromCurrency} not found.");
                return amount / fromRate.Value;
            }

            var fromRateX = rates.FirstOrDefault(r => r.CurrencyCode == fromCurrency)?.Rate;
            var toRateX = rates.FirstOrDefault(r => r.CurrencyCode == toCurrency)?.Rate;

            if (fromRateX == null || toRateX == null)
                throw new Exception($"Rates for {fromCurrency} or {toCurrency} not found.");

            return amount / fromRateX.Value * toRateX.Value;
        }



    }
}
