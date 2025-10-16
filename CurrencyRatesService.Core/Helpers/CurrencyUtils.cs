using NMoneys;

namespace CurrencyRatesService.Core.Helpers
{
    public class CurrencyUtils
    {
        public static string Parse(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Currency code cannot be empty.");

            if (!Enum.TryParse(code.ToUpper(), out CurrencyIsoCode result))
                throw new ArgumentException($"Invalid currency code: {code}");

            return result.ToString();
        }
    }
}
