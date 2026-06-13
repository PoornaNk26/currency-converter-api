using CurrencyConverter.Api.DTOs;
using CurrencyConverter.Api.Models;

namespace CurrencyConverter.Api.Services;

public interface ICurrencyConversionService
{
    ConversionServiceResult Convert(ConvertCurrencyRequest request);
}
