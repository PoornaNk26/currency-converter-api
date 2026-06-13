using System.Globalization;

namespace CurrencyConverter.Api.Providers;

public sealed class ExchangeRateProvider : IExchangeRateProvider
{
    private readonly IConfiguration _configuration;

    public ExchangeRateProvider(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public bool TryGetExchangeRate(string sourceCurrency, string targetCurrency, out decimal exchangeRate)
    {
        var rateKey = BuildRateKey(sourceCurrency, targetCurrency);
        var configuredRate = _configuration[rateKey];

        return decimal.TryParse(
            configuredRate,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out exchangeRate)
            && exchangeRate > 0;
    }

    private static string BuildRateKey(string sourceCurrency, string targetCurrency)
    {
        return $"{NormalizeCurrency(sourceCurrency)}_TO_{NormalizeCurrency(targetCurrency)}";
    }

    private static string NormalizeCurrency(string currency)
    {
        return currency.Trim().ToUpperInvariant();
    }
}
