# Currency Converter API

## Overview

This is a small ASP.NET Core Web API for converting currency amounts between USD, INR, and EUR.

The main endpoint is:

```http
GET /convert?sourceCurrency=USD&targetCurrency=INR&amount=100
```

Successful response:

```json
{
  "exchangeRate": 74.00,
  "convertedAmount": 7400.00
}
```

## Requirements Covered

- ASP.NET Core Web API
- `GET /convert` endpoint
- Query parameters: `sourceCurrency`, `targetCurrency`, `amount`
- Supported currencies: USD, INR, EUR
- Exchange rates loaded from `exchangeRates.json`
- Environment variables override JSON values
- JSON reload is enabled with `reloadOnChange: true`
- Validation for missing/unsupported currencies and invalid amount
- Same-currency conversion returns rate `1`
- Clear 400 responses for validation/business errors
- Global middleware for unexpected errors
- Logging for successful conversions and validation failures
- Unit tests using xUnit and Moq

## Tech Stack

- .NET 8
- ASP.NET Core Web API
- xUnit
- Moq
- Swagger

## Prerequisites

Install the .NET 8 SDK or newer:

```bash
dotnet --version
```

If this command says `dotnet: command not found`, install the SDK from:

```text
https://dotnet.microsoft.com/download
```

## Folder Structure

```text
CurrencyConverter.Api
|-- Controllers
|-- DTOs
|-- Models
|-- Services
|-- Providers
|-- Validators
|-- Middleware
|-- exchangeRates.json
|-- appsettings.json
`-- Program.cs

CurrencyConverter.Tests
|-- Services
|-- Providers
`-- Validators
```

## Design Decisions

I kept the solution intentionally simple because the problem scope is small. I avoided database/repository/CQRS/Clean Architecture because they would be unnecessary. However, I separated controller, service, provider, validator, and middleware so the solution is testable, maintainable, and easy to explain.

- Controller handles HTTP concerns only: query params, status codes, response mapping.
- Service contains business conversion flow: validation, rate lookup, calculation, and logging.
- Provider isolates exchange rate lookup from configuration.
- Validator keeps input rules separate and easy to test.
- Interfaces are used where they improve dependency injection and mocking.
- `decimal` is used for currency values to avoid floating-point precision issues.
- Currency input is normalized using `Trim()` and `ToUpperInvariant()`.

## How To Run

From the solution root:

```bash
dotnet restore
dotnet build
dotnet run --project CurrencyConverter.Api --urls http://localhost:5055
```

Swagger is available in development mode:

```text
http://localhost:5055/swagger
```

## How To Test

```bash
dotnet test
```

Current test coverage includes:

- Happy path conversion
- Lowercase/trimmed currency normalization
- Same-currency conversion
- Invalid source currency
- Invalid target currency
- Negative amount
- Zero amount
- Missing exchange rate
- Configuration rate lookup
- Configuration override behavior
- Success and validation logging behavior

## Sample API Calls

Happy path:

```bash
curl "http://localhost:5055/convert?sourceCurrency=USD&targetCurrency=INR&amount=100"
```

Response:

```json
{"exchangeRate":74.00,"convertedAmount":7400.00}
```

Lowercase input is supported:

```bash
curl "http://localhost:5055/convert?sourceCurrency=usd&targetCurrency=inr&amount=100"
```

Invalid source currency:

```bash
curl "http://localhost:5055/convert?sourceCurrency=ABC&targetCurrency=INR&amount=100"
```

Response:

```json
{"message":"Unsupported sourceCurrency 'ABC'. Supported currencies are USD, INR, EUR."}
```

Same-currency conversion:

```bash
curl "http://localhost:5055/convert?sourceCurrency=USD&targetCurrency=USD&amount=100"
```

Response:

```json
{"exchangeRate":1,"convertedAmount":100}
```

## Environment Variable Override

`exchangeRates.json` is loaded first and environment variables are loaded after it. Because ASP.NET Core configuration providers are order-based, environment variables override JSON values.

On macOS/Linux:

```bash
export USD_TO_INR=81.00
dotnet run --project CurrencyConverter.Api --urls http://localhost:5055
```

Then call:

```bash
curl "http://localhost:5055/convert?sourceCurrency=USD&targetCurrency=INR&amount=100"
```

Expected response:

```json
{"exchangeRate":81.00,"convertedAmount":8100.00}
```

## Dynamic Reload

`exchangeRates.json` is registered with:

```csharp
AddJsonFile("exchangeRates.json", optional: false, reloadOnChange: true)
```

The provider reads `IConfiguration` on each request instead of caching rates permanently. This keeps the implementation simple and allows JSON rate changes to be picked up without restarting the application.

## Error Handling

Validation and business input problems return HTTP 400 with a clear message. Examples include unsupported currencies, missing rates, and amounts less than or equal to zero.

Unexpected exceptions are handled by global middleware and return a generic HTTP 500 message without exposing stack traces or raw exception details.

## Interview Notes

- A database is not used because the assignment explicitly asks for a local JSON file plus environment variables.
- A repository layer is not used because there is no persistence abstraction to protect yet.
- Full Clean Architecture is intentionally avoided because it would add ceremony for a small API.
- The chosen structure still demonstrates SOLID basics: single responsibility, dependency injection, small interfaces, and replaceable implementations.
