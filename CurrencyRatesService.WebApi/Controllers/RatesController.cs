using CurrencyRatesService.WebApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CurrencyRatesService.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RatesController : ControllerBase
    {
        //private readonly RatesDbContext _db; no need any more since we read from cashe

        private readonly CurrencyRateService _rateService;

        public RatesController(CurrencyRateService rateService)
        {
            _rateService = rateService;
        }


        [EnableRateLimiting("PerIpPolicy")]
        [HttpGet]
        public async Task<IActionResult> GetRates()
        {
            // querying the database directly
            //var rates = await _db.CurrencyRates.ToListAsync();

            //read from cashe
            var rates = await _rateService.GetRatesAsync();
            return Ok(rates);
        }
    }
}
