using CurrencyConverter.Api.DTOs;
using CurrencyConverter.Api.Models;

namespace CurrencyConverter.Api.Validators;

public sealed class CurrencyValidator : ICurrencyValidator
{
    private static readonly HashSet<string> SupportedCurrencies = new(StringComparer.OrdinalIgnoreCase)
    {
        "USD",
        "INR",
        "EUR"
    };

    public CurrencyValidationResult Validate(ConvertCurrencyRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.SourceCurrency))
        {
            return CurrencyValidationResult.Failure("sourceCurrency is required.");
        }

        if (string.IsNullOrWhiteSpace(request.TargetCurrency))
        {
            return CurrencyValidationResult.Failure("targetCurrency is required.");
        }

        if (request.Amount <= 0)
        {
            return CurrencyValidationResult.Failure("amount must be greater than 0.");
        }

        var sourceCurrency = NormalizeCurrency(request.SourceCurrency);
        var targetCurrency = NormalizeCurrency(request.TargetCurrency);

        if (!SupportedCurrencies.Contains(sourceCurrency))
        {
            return CurrencyValidationResult.Failure(
                $"Unsupported sourceCurrency '{sourceCurrency}'. Supported currencies are USD, INR, EUR.");
        }

        if (!SupportedCurrencies.Contains(targetCurrency))
        {
            return CurrencyValidationResult.Failure(
                $"Unsupported targetCurrency '{targetCurrency}'. Supported currencies are USD, INR, EUR.");
        }

        return CurrencyValidationResult.Success(sourceCurrency, targetCurrency, request.Amount);
    }

    private static string NormalizeCurrency(string currency)
    {
        return currency.Trim().ToUpperInvariant();
    }
}
