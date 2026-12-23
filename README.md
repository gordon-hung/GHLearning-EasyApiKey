# ghlearning-apikey-sample

[![.NET](https://github.com/gordon-hung/ghlearning-apikey-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-apikey-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-apikey-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-apikey-sample/graph/badge.svg?token=UCJmfOS6nI)](https://codecov.io/gh/gordon-hung/ghlearning-apikey-sample)

**English** | [繁體中文](README.zh-TW.md)

A layered ASP.NET Core Web API that demonstrates **API key authorization**. Key validation, authorization logic and configuration are kept separate, which makes the solution easy to extend and test. The API key is sent in an HTTP header and validated by a custom authorization handler.

## Tech stack

- .NET 11 / ASP.NET Core Web API
- ASP.NET Core authorization (custom `IAuthorizationHandler` and requirement)
- MediatR 12
- OpenTelemetry (OTLP, Prometheus) and `prometheus-net`
- Swagger UI with an `ApiKey` security scheme
- xUnit, NSubstitute and `Microsoft.AspNetCore.Mvc.Testing`

## Project structure

| Project | Responsibility |
|---|---|
| `GHLearning.ApiKeySample.Core` | Core interfaces and entities, e.g. `IApiKeyRepository` and `ApiKeyEntity` (`Code`, `Name`, `Description`, `Secret`). |
| `GHLearning.ApiKeySample.Application` | MediatR requests and handlers (weather forecast query stream). |
| `GHLearning.ApiKeySample.Infrastructure` | API key implementation and authorization: `ApiKeyRepository` validates keys against `ApiKeyOptions`; `ApiKeyAuthorizationHandler` reads the key from the HTTP header; `ApiKeyRequirement` marks the requirement. |
| `GHLearning.ApiKeySample.SharedKernel` | Shared constants such as `HttpHeaderConsts.ApiKeyHeaderName` (`X-API-KEY`). |
| `GHLearning.ApiKeySample.WebApi` | Web API entry point: registers authorization services and middleware, and protects controllers. |
| `tests/*` | Unit and integration tests for the authorization flow and key validation. |

## How API key authorization works

1. **Configure keys** - add one or more `ApiKeyEntity` items to `ApiKeyOptions:ApiKeys` in `appsettings.json` (or in code).
2. **Send the key** - the client adds the `X-API-KEY` header (case-insensitive, e.g. `X-Api-Key`) to the request.
3. **Authorize** - `ApiKeyAuthorizationHandler` reads the header and calls `IApiKeyRepository.ValidationAsync`. A known key succeeds; otherwise the request is rejected with `401 Unauthorized`.
4. **Test** - the test projects cover a valid key, a missing key and an invalid key.

```csharp
// Read the header
if (httpContext.Request.Headers.TryGetValue(HttpHeaderConsts.ApiKeyHeaderName, out var extractedApiKey))
{
    if (await apiKeyRepository.ValidationAsync(extractedApiKey!))
    {
        context.Succeed(requirement);
    }
}
```

## Getting started

Prerequisite: [.NET 11 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/GHLearning.ApiKeySample.WebApi
```

Open Swagger UI, click **Authorize**, enter a key from `ApiKeyOptions:ApiKeys`, then call `GET /api/WeatherForecast`. Prometheus metrics are exposed at `/metrics`.

See `Program.cs` in the WebApi project for the full registration of the authorization services.

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
