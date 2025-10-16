using CurrencyRatesService.Core.DTO;
using CurrencyRatesService.Core.Models;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Json;

namespace CurrencyRatesService.Tests
{
    public class WalletIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public WalletIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }



        [Fact]
        public async Task GetRates_ReturnsExchangeRates()
        {
            var response = await _client.GetAsync("/api/Rates");
            response.EnsureSuccessStatusCode();

            var rates = await response.Content.ReadFromJsonAsync<List<CurrencyRate>>();
            Assert.NotNull(rates);
            Assert.NotEmpty(rates);
        }



        [Fact]
        public async Task GetWalletBalanceInDifferentCurrency_ReturnsConvertedBalance()
        {

            String user = new Random().Next(1, 1001).ToString();
            var wallet = new
            {
                userId = user,
                currencyCode = "PLN",
                balance = 200.0m
            };
            // POST /api/wallets 
            var createResponse = await _client.PostAsJsonAsync("/api/wallets", wallet);
            createResponse.EnsureSuccessStatusCode();

            var createdWallets = await createResponse.Content.ReadFromJsonAsync<Wallet>();

            var walletId = createdWallets.Id;
            var currencyCode = createdWallets.CurrencyCode;
            var UserId = createdWallets.UserId;



            //GET api/wallets/{userId}
            var getResponse = await _client.GetAsync($"/api/wallets/{UserId}");
            getResponse.EnsureSuccessStatusCode();
            var retrievedWallet = await getResponse.Content.ReadFromJsonAsync<List<Wallet>>();
            var walletUser = retrievedWallet.FirstOrDefault(w =>
                 w.UserId == user &&
                 w.CurrencyCode == "PLN" &&
                 w.Balance == 200.0m);
            Assert.NotNull(walletUser);
            Assert.Equal(user, walletUser.UserId);
            Assert.Equal("PLN", walletUser.CurrencyCode);
            Assert.Equal(200.0m, walletUser.Balance);



            // api /wallets/balance /{walletId} converted
            var balanceConvertedResponse = await _client.GetAsync($"/api/wallets/balance/{walletId}?currency=EUR");
            balanceConvertedResponse.EnsureSuccessStatusCode();
            var result = await balanceConvertedResponse.Content.ReadFromJsonAsync<WalletBalanceConverted>();
            Assert.NotNull(result);
            Assert.Equal("PLN", result.OriginalCurrency);
            Assert.Equal("EUR", result.RequestedCurrency);





            ///api/wallets/{walletId}/adjustbalance
            var response = await _client.PostAsync($"/api/Wallets/{walletId}/adjustbalance?amount=134&currency=EUR&strategy=add", null);
            response.EnsureSuccessStatusCode();

            var balanceResponse = await response.Content.ReadFromJsonAsync<WalletBalanceResponse>();
            Assert.IsType<decimal>(balanceResponse.Balance);
            Assert.Equal(walletId, balanceResponse.Id);

        }



    }

}
