using CurrencyConverter.Api.DTOs;
using CurrencyConverter.Api.Providers;
using CurrencyConverter.Api.Services;
using CurrencyConverter.Api.Validators;
using Microsoft.Extensions.Logging;
using Moq;

namespace CurrencyConverter.Tests.Services;

public sealed class CurrencyConversionServiceTests
{
    private readonly Mock<IExchangeRateProvider> _exchangeRateProvider = new();
    private readonly Mock<ILogger<CurrencyConversionService>> _logger = new();

    [Fact]
    public void Convert_WhenUsdToInr_ReturnsExpectedExchangeRateAndConvertedAmount()
    {
        var exchangeRate = 74.00m;
        _exchangeRateProvider
            .Setup(provider => provider.TryGetExchangeRate("USD", "INR", out exchangeRate))
            .Returns(true);

        var service = CreateService();

        var result = service.Convert(new ConvertCurrencyRequest
        {
            SourceCurrency = "USD",
            TargetCurrency = "INR",
            Amount = 100m
        });

        Assert.True(result.IsSuccess);
        Assert.Equal(74.00m, result.Result!.ExchangeRate);
        Assert.Equal(7400.00m, result.Result.ConvertedAmount);
    }

    [Fact]
    public void Convert_WhenCurrencyInputIsLowercase_NormalizesBeforeRateLookup()
    {
        var exchangeRate = 74.00m;
        _exchangeRateProvider
            .Setup(provider => provider.TryGetExchangeRate("USD", "INR", out exchangeRate))
            .Returns(true);

        var service = CreateService();

        var result = service.Convert(new ConvertCurrencyRequest
        {
            SourceCurrency = " usd ",
            TargetCurrency = "inr",
            Amount = 10m
        });

        Assert.True(result.IsSuccess);
        Assert.Equal(740.00m, result.Result!.ConvertedAmount);
        _exchangeRateProvider.Verify(
            provider => provider.TryGetExchangeRate("USD", "INR", out exchangeRate),
            Times.Once);
    }

    [Fact]
    public void Convert_WhenSourceAndTargetCurrencyAreSame_ReturnsRateOneAndSameAmount()
    {
        var service = CreateService();

        var result = service.Convert(new ConvertCurrencyRequest
        {
            SourceCurrency = "EUR",
            TargetCurrency = "EUR",
            Amount = 125.50m
        });

        Assert.True(result.IsSuccess);
        Assert.Equal(1m, result.Result!.ExchangeRate);
        Assert.Equal(125.50m, result.Result.ConvertedAmount);
        _exchangeRateProvider.Verify(
            provider => provider.TryGetExchangeRate(It.IsAny<string>(), It.IsAny<string>(), out It.Ref<decimal>.IsAny),
            Times.Never);
    }

    [Fact]
    public void Convert_WhenExchangeRateIsMissing_ReturnsBusinessError()
    {
        var exchangeRate = 0m;
        _exchangeRateProvider
            .Setup(provider => provider.TryGetExchangeRate("USD", "INR", out exchangeRate))
            .Returns(false);

        var service = CreateService();

        var result = service.Convert(new ConvertCurrencyRequest
        {
            SourceCurrency = "USD",
            TargetCurrency = "INR",
            Amount = 100m
        });

        Assert.False(result.IsSuccess);
        Assert.Equal("Exchange rate for USD to INR is not configured.", result.ErrorMessage);
    }

    [Fact]
    public void Convert_WhenConversionSucceeds_LogsSuccessfulConversion()
    {
        var exchangeRate = 74.00m;
        _exchangeRateProvider
            .Setup(provider => provider.TryGetExchangeRate("USD", "INR", out exchangeRate))
            .Returns(true);

        var service = CreateService();

        service.Convert(new ConvertCurrencyRequest
        {
            SourceCurrency = "USD",
            TargetCurrency = "INR",
            Amount = 100m
        });

        VerifyLog(LogLevel.Information, "Converted");
    }

    [Fact]
    public void Convert_WhenValidationFails_ReturnsValidationErrorAndLogsWarning()
    {
        var service = CreateService();

        var result = service.Convert(new ConvertCurrencyRequest
        {
            SourceCurrency = "ABC",
            TargetCurrency = "INR",
            Amount = 100m
        });

        Assert.False(result.IsSuccess);
        Assert.Equal("Unsupported sourceCurrency 'ABC'. Supported currencies are USD, INR, EUR.", result.ErrorMessage);
        VerifyLog(LogLevel.Warning, "validation failed");
    }

    private CurrencyConversionService CreateService()
    {
        return new CurrencyConversionService(
            _exchangeRateProvider.Object,
            new CurrencyValidator(),
            _logger.Object);
    }

    private void VerifyLog(LogLevel logLevel, string messagePart)
    {
        _logger.Verify(
            logger => logger.Log(
                logLevel,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((value, _) => value.ToString()!.Contains(messagePart)),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}
