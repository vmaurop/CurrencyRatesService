using CurrencyRatesService.Core.Models;
using CurrencyRatesService.Gateway.Config;
using Microsoft.Extensions.Options;
using System.Globalization;
using System.Xml.Linq;


namespace CurrencyRatesService.Gateway
{
    public class EcbGateway : Interfaces.IEcbGateway
    {


        private readonly HttpClient _httpClient;
        private readonly string _ecbUrl;

        public EcbGateway(HttpClient httpClient, IOptions<EcbSettings> settings)
        {
            _httpClient = httpClient;
            _ecbUrl = settings.Value.Url;  // DI Options Patter
        }



        public async Task<string> GetRatesXmlAsync()
        {
            return await _httpClient.GetStringAsync(_ecbUrl);
        }

        public List<CurrencyRate> ParseRates(string xml)
        {

            var xdoc = XDocument.Parse(xml);

            XNamespace ns = "http://www.ecb.int/vocabulary/2002-08-01/eurofxref";


            var dateNode = xdoc.Descendants(ns + "Cube")
                               .FirstOrDefault(e => e.Attribute("time") != null);

            if (dateNode == null)
                return new List<Core.Models.CurrencyRate>();

            var date = DateTime.Parse(dateNode.Attribute("time")?.Value ?? throw new InvalidOperationException("Date attribute is missing."));

            var rates = dateNode.Elements(ns + "Cube")
                                .Select(e => new CurrencyRate
                                {
                                    CurrencyCode = e.Attribute("currency")?.Value ?? throw new InvalidOperationException("Currency attribute is missing."),
                                    Rate = decimal.Parse(e.Attribute("rate")?.Value ?? throw new InvalidOperationException("Rate attribute is missing."), CultureInfo.InvariantCulture),
                                    Timestamp = date
                                })
                                .ToList();

            return rates;
        }

        public async Task<List<CurrencyRate>> GetLatestRatesAsync()
        {
            var xml = await GetRatesXmlAsync();
            return ParseRates(xml);
        }
    }
}
