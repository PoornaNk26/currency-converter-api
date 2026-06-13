using CurrencyConverter.Api.DTOs;
using CurrencyConverter.Api.Models;

namespace CurrencyConverter.Api.Validators;

public interface ICurrencyValidator
{
    CurrencyValidationResult Validate(ConvertCurrencyRequest request);
}
