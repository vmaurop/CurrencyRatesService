namespace CurrencyRatesService.Core.Models


{
    public class CurrencyRate
    {
        [System.Text.Json.Serialization.JsonIgnore]
        public long Id { get; set; }
        public string CurrencyCode { get; set; }
        public decimal Rate { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
