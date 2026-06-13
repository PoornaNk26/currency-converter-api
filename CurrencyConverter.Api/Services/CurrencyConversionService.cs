using CurrencyConverter.Api.DTOs;
using CurrencyConverter.Api.Models;
using CurrencyConverter.Api.Providers;
using CurrencyConverter.Api.Validators;

namespace CurrencyConverter.Api.Services;

public sealed class CurrencyConversionService : ICurrencyConversionService
{
    private readonly IExchangeRateProvider _exchangeRateProvider;
    private readonly ICurrencyValidator _currencyValidator;
    private readonly ILogger<CurrencyConversionService> _logger;

    public CurrencyConversionService(
        IExchangeRateProvider exchangeRateProvider,
        ICurrencyValidator currencyValidator,
        ILogger<CurrencyConversionService> logger)
    {
        _exchangeRateProvider = exchangeRateProvider;
        _currencyValidator = currencyValidator;
        _logger = logger;
    }

    public ConversionServiceResult Convert(ConvertCurrencyRequest request)
    {
        var validationResult = _currencyValidator.Validate(request);
        if (!validationResult.IsValid)
        {
            _logger.LogWarning("Currency conversion validation failed: {ErrorMessage}", validationResult.ErrorMessage);
            return ConversionServiceResult.Failure(validationResult.ErrorMessage!);
        }

        if (validationResult.SourceCurrency == validationResult.TargetCurrency)
        {
            var sameCurrencyResult = new ConversionResult(1m, validationResult.Amount);
            _logger.LogInformation(
                "Converted {Amount} {SourceCurrency} to {TargetCurrency} using exchange rate {ExchangeRate}",
                validationResult.Amount,
                validationResult.SourceCurrency,
                validationResult.TargetCurrency,
                sameCurrencyResult.ExchangeRate);

            return ConversionServiceResult.Success(sameCurrencyResult);
        }

        if (!_exchangeRateProvider.TryGetExchangeRate(
                validationResult.SourceCurrency,
                validationResult.TargetCurrency,
                out var exchangeRate))
        {
            var errorMessage =
                $"Exchange rate for {validationResult.SourceCurrency} to {validationResult.TargetCurrency} is not configured.";

            _logger.LogWarning(
                "Exchange rate missing for {SourceCurrency} to {TargetCurrency}",
                validationResult.SourceCurrency,
                validationResult.TargetCurrency);

            return ConversionServiceResult.Failure(errorMessage);
        }

        var convertedAmount = validationResult.Amount * exchangeRate;
        var result = new ConversionResult(exchangeRate, convertedAmount);

        _logger.LogInformation(
            "Converted {Amount} {SourceCurrency} to {TargetCurrency} using exchange rate {ExchangeRate}",
            validationResult.Amount,
            validationResult.SourceCurrency,
            validationResult.TargetCurrency,
            exchangeRate);

        return ConversionServiceResult.Success(result);
    }
}
