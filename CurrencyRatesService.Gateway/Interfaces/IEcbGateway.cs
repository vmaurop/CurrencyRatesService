namespace CurrencyRatesService.Gateway.Interfaces
{
    public interface IEcbGateway
    {
        Task<string> GetRatesXmlAsync();
        List<Core.Models.CurrencyRate> ParseRates(string xml);
        Task<List<Core.Models.CurrencyRate>> GetLatestRatesAsync();
    }
}
