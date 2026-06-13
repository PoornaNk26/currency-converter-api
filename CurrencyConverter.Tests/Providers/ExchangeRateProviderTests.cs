using CurrencyConverter.Api.Providers;
using Microsoft.Extensions.Configuration;

namespace CurrencyConverter.Tests.Providers;

public sealed class ExchangeRateProviderTests
{
    [Fact]
    public void TryGetExchangeRate_WhenRateExistsInConfiguration_ReturnsRate()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["USD_TO_INR"] = "74.00"
            })
            .Build();

        var provider = new ExchangeRateProvider(configuration);

        var found = provider.TryGetExchangeRate("USD", "INR", out var exchangeRate);

        Assert.True(found);
        Assert.Equal(74.00m, exchangeRate);
    }

    [Fact]
    public void TryGetExchangeRate_WhenLaterConfigurationOverridesEarlierValue_ReturnsOverriddenRate()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["USD_TO_INR"] = "74.00"
            })
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["USD_TO_INR"] = "81.00"
            })
            .Build();

        var provider = new ExchangeRateProvider(configuration);

        var found = provider.TryGetExchangeRate("USD", "INR", out var exchangeRate);

        Assert.True(found);
        Assert.Equal(81.00m, exchangeRate);
    }

    [Fact]
    public void TryGetExchangeRate_WhenRateIsMissing_ReturnsFalse()
    {
        var configuration = new ConfigurationBuilder().Build();
        var provider = new ExchangeRateProvider(configuration);

        var found = provider.TryGetExchangeRate("USD", "INR", out var exchangeRate);

        Assert.False(found);
        Assert.Equal(0m, exchangeRate);
    }
}
