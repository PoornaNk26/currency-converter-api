using CurrencyConverter.Api.DTOs;
using CurrencyConverter.Api.Validators;

namespace CurrencyConverter.Tests.Validators;

public sealed class CurrencyValidatorTests
{
    private readonly CurrencyValidator _validator = new();

    [Fact]
    public void Validate_WhenSourceCurrencyIsInvalid_ReturnsValidationFailure()
    {
        var result = _validator.Validate(new ConvertCurrencyRequest
        {
            SourceCurrency = "ABC",
            TargetCurrency = "INR",
            Amount = 100m
        });

        Assert.False(result.IsValid);
        Assert.Equal("Unsupported sourceCurrency 'ABC'. Supported currencies are USD, INR, EUR.", result.ErrorMessage);
    }

    [Fact]
    public void Validate_WhenTargetCurrencyIsInvalid_ReturnsValidationFailure()
    {
        var result = _validator.Validate(new ConvertCurrencyRequest
        {
            SourceCurrency = "USD",
            TargetCurrency = "XYZ",
            Amount = 100m
        });

        Assert.False(result.IsValid);
        Assert.Equal("Unsupported targetCurrency 'XYZ'. Supported currencies are USD, INR, EUR.", result.ErrorMessage);
    }

    [Fact]
    public void Validate_WhenAmountIsNegative_ReturnsValidationFailure()
    {
        var result = _validator.Validate(new ConvertCurrencyRequest
        {
            SourceCurrency = "USD",
            TargetCurrency = "INR",
            Amount = -1m
        });

        Assert.False(result.IsValid);
        Assert.Equal("amount must be greater than 0.", result.ErrorMessage);
    }

    [Fact]
    public void Validate_WhenAmountIsZero_ReturnsValidationFailure()
    {
        var result = _validator.Validate(new ConvertCurrencyRequest
        {
            SourceCurrency = "USD",
            TargetCurrency = "INR",
            Amount = 0m
        });

        Assert.False(result.IsValid);
        Assert.Equal("amount must be greater than 0.", result.ErrorMessage);
    }

    [Fact]
    public void Validate_WhenCurrenciesAreSupported_NormalizesInput()
    {
        var result = _validator.Validate(new ConvertCurrencyRequest
        {
            SourceCurrency = " usd ",
            TargetCurrency = " inr ",
            Amount = 100m
        });

        Assert.True(result.IsValid);
        Assert.Equal("USD", result.SourceCurrency);
        Assert.Equal("INR", result.TargetCurrency);
    }
}
