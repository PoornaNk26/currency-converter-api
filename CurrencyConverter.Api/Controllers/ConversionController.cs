using CurrencyConverter.Api.DTOs;
using CurrencyConverter.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConverter.Api.Controllers;

[ApiController]
[Route("")]
public sealed class ConversionController : ControllerBase
{
    private readonly ICurrencyConversionService _currencyConversionService;

    public ConversionController(ICurrencyConversionService currencyConversionService)
    {
        _currencyConversionService = currencyConversionService;
    }

    [HttpGet("convert")]
    [ProducesResponseType(typeof(ConvertCurrencyResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public IActionResult Convert([FromQuery] ConvertCurrencyRequest request)
    {
        var conversionResult = _currencyConversionService.Convert(request);
        if (!conversionResult.IsSuccess)
        {
            return BadRequest(new ErrorResponse(conversionResult.ErrorMessage!));
        }

        return Ok(new ConvertCurrencyResponse
        {
            ExchangeRate = conversionResult.Result!.ExchangeRate,
            ConvertedAmount = conversionResult.Result.ConvertedAmount
        });
    }
}
