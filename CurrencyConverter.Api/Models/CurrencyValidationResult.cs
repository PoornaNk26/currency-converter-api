namespace CurrencyConverter.Api.Models;

public sealed class CurrencyValidationResult
{
    private CurrencyValidationResult(
        bool isValid,
        string sourceCurrency,
        string targetCurrency,
        decimal amount,
        string? errorMessage)
    {
        IsValid = isValid;
        SourceCurrency = sourceCurrency;
        TargetCurrency = targetCurrency;
        Amount = amount;
        ErrorMessage = errorMessage;
    }

    public bool IsValid { get; }

    public string SourceCurrency { get; }

    public string TargetCurrency { get; }

    public decimal Amount { get; }

    public string? ErrorMessage { get; }

    public static CurrencyValidationResult Success(string sourceCurrency, string targetCurrency, decimal amount)
    {
        return new CurrencyValidationResult(true, sourceCurrency, targetCurrency, amount, null);
    }

    public static CurrencyValidationResult Failure(string errorMessage)
    {
        return new CurrencyValidationResult(false, string.Empty, string.Empty, 0, errorMessage);
    }
}
