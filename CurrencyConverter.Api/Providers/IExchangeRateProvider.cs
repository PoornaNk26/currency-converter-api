namespace CurrencyConverter.Api.Providers;

public interface IExchangeRateProvider
{
    bool TryGetExchangeRate(string sourceCurrency, string targetCurrency, out decimal exchangeRate);
}
