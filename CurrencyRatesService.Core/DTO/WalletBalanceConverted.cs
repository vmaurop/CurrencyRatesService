namespace CurrencyRatesService.Core.DTO
{
    public class WalletBalanceConverted
    {

        public long WalletId { get; set; }
        public long UserId { get; set; }
        public decimal Balance { get; set; }
        public string OriginalCurrency { get; set; }
        public string RequestedCurrency { get; set; }
    }
}

