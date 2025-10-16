using CurrencyRatesService.Gateway;

namespace CurrencyRatesService.Tests
{
    public class EcbGatewayTests
    {
        EcbGateway gateway;

        HttpClient httpClient;

        public EcbGatewayTests()
        {
            httpClient = new HttpClient();
            var settings = Microsoft.Extensions.Options.Options.Create(new CurrencyRatesService.Gateway.Config.EcbSettings
            {
                Url = "https://www.ecb.europa.eu/stats/eurofxref/eurofxref-daily.xml"
            });
            gateway = new EcbGateway(httpClient, settings);
        }


        [Fact]
        public async Task ShouldFetchXmlFromEcb()
        {
            var xml = await gateway.GetRatesXmlAsync();

            Assert.Contains("<Cube", xml); // basic check for XML content
        }

        [Fact] // --> This is a test. Run it and report the result
        public async Task ShouldParseXmlFromEcb()
        {
            var xml = await gateway.GetRatesXmlAsync();

            var rates = gateway.ParseRates(xml);


            Assert.NotEmpty(rates); // Check that we got at least one rate
            Assert.Contains(rates, r => r.CurrencyCode == "BRL"); //check we have BRL
                                                                  //  Assert.All(rates, r => Assert.Equal(new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day), r.Timestamp)); // assert all rates have the expected date
        }


        [Fact]
        public void ShouldParseStaticXml()
        {
            // Arrange: sample ECB-like XML
            var xmlPath = Path.Combine("TestData", "sample-ecb.xml");
            var xml = File.ReadAllText(xmlPath);

            var rates = gateway.ParseRates(xml);

            // Assert
            Assert.Equal(2, rates.Count);
            Assert.Contains(rates, r => r.CurrencyCode == "USD" && r.Rate == 1.05m);
            Assert.Contains(rates, r => r.CurrencyCode == "GBP" && r.Rate == 0.87m);
        }

    }
}