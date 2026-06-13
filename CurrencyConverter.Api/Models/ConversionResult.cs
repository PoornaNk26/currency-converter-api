namespace CurrencyConverter.Api.Models;

public sealed class ConversionResult
{
    public ConversionResult(decimal exchangeRate, decimal convertedAmount)
    {
        ExchangeRate = exchangeRate;
        ConvertedAmount = convertedAmount;
    }

    public decimal ExchangeRate { get; }

    public decimal ConvertedAmount { get; }
}
