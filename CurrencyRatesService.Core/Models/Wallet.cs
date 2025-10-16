namespace CurrencyRatesService.Core.Models
{
    public class Wallet
    {

        public long Id { get; set; }  // Primary key
        public string UserId { get; set; } = string.Empty;  // Owner of the wallet
        public string CurrencyCode { get; set; } = string.Empty;  // e.g. "USD"

        public decimal Balance { get; set; }

    }

}
