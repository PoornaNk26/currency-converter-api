namespace CurrencyConverter.Api.Models;

public sealed class ConversionServiceResult
{
    private ConversionServiceResult(bool isSuccess, ConversionResult? result, string? errorMessage)
    {
        IsSuccess = isSuccess;
        Result = result;
        ErrorMessage = errorMessage;
    }

    public bool IsSuccess { get; }

    public ConversionResult? Result { get; }

    public string? ErrorMessage { get; }

    public static ConversionServiceResult Success(ConversionResult result)
    {
        return new ConversionServiceResult(true, result, null);
    }

    public static ConversionServiceResult Failure(string errorMessage)
    {
        return new ConversionServiceResult(false, null, errorMessage);
    }
}
