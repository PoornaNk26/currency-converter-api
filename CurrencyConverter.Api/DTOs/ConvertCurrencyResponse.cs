namespace CurrencyConverter.Api.DTOs;

public sealed class ConvertCurrencyResponse
{
    public decimal ExchangeRate { get; set; }

    public decimal ConvertedAmount { get; set; }
}
