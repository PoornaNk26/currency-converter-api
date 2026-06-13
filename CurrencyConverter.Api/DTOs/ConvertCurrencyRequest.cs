namespace CurrencyConverter.Api.DTOs;

public sealed class ConvertCurrencyRequest
{
    public string? SourceCurrency { get; set; }

    public string? TargetCurrency { get; set; }

    public decimal Amount { get; set; }
}
