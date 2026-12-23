# ghlearning-apikey-sample

[![.NET](https://github.com/gordon-hung/ghlearning-apikey-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-apikey-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-apikey-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-apikey-sample/graph/badge.svg?token=UCJmfOS6nI)](https://codecov.io/gh/gordon-hung/ghlearning-apikey-sample)

[English](README.md) | **繁體中文**

以分層架構實作 **API 金鑰授權** 的 ASP.NET Core Web API。金鑰驗證、授權邏輯與設定彼此分離，易於擴充與測試。API 金鑰透過 HTTP Header 傳遞，並由自訂的授權處理器驗證。

## 技術堆疊

- .NET 11 / ASP.NET Core Web API
- ASP.NET Core 授權（自訂 `IAuthorizationHandler` 與 requirement）
- MediatR 12
- OpenTelemetry（OTLP、Prometheus）與 `prometheus-net`
- Swagger UI，含 `ApiKey` 安全性設定
- xUnit、NSubstitute 與 `Microsoft.AspNetCore.Mvc.Testing`

## 專案結構

| 專案 | 職責 |
|---|---|
| `GHLearning.ApiKeySample.Core` | 定義核心介面與實體，例如 `IApiKeyRepository` 與 `ApiKeyEntity`（`Code`、`Name`、`Description`、`Secret`）。 |
| `GHLearning.ApiKeySample.Application` | MediatR 請求與處理器（天氣預報查詢串流）。 |
| `GHLearning.ApiKeySample.Infrastructure` | ApiKey 實作與授權邏輯：`ApiKeyRepository` 依 `ApiKeyOptions` 驗證金鑰；`ApiKeyAuthorizationHandler` 從 HTTP Header 讀取金鑰；`ApiKeyRequirement` 作為授權需求標記。 |
| `GHLearning.ApiKeySample.SharedKernel` | 共用常數，例如 `HttpHeaderConsts.ApiKeyHeaderName`（`X-API-KEY`）。 |
| `GHLearning.ApiKeySample.WebApi` | Web API 入口：註冊授權服務與中介軟體，並保護 Controller。 |
| `tests/*` | 針對授權流程與金鑰驗證的單元測試與整合測試。 |

## ApiKey 授權流程

1. **設定 ApiKey**：在 `appsettings.json` 的 `ApiKeyOptions:ApiKeys`（或程式碼）中設定一組或多組 `ApiKeyEntity`。
2. **傳送金鑰**：Client 在 HTTP Header 加入 `X-API-KEY`（不分大小寫，例如 `X-Api-Key`）。
3. **授權**：`ApiKeyAuthorizationHandler` 讀取 Header 中的金鑰並呼叫 `IApiKeyRepository.ValidationAsync`。金鑰存在則授權成功，否則回傳 `401 Unauthorized`。
4. **測試**：測試專案模擬正確金鑰、缺少金鑰與錯誤金鑰等情境。

```csharp
// 取得 Header
if (httpContext.Request.Headers.TryGetValue(HttpHeaderConsts.ApiKeyHeaderName, out var extractedApiKey))
{
    if (await apiKeyRepository.ValidationAsync(extractedApiKey!))
    {
        context.Succeed(requirement);
    }
}
```

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download)。

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/GHLearning.ApiKeySample.WebApi
```

開啟 Swagger UI，按 **Authorize** 輸入 `ApiKeyOptions:ApiKeys` 中的金鑰，再呼叫 `GET /api/WeatherForecast`。Prometheus 指標位於 `/metrics`。

完整的授權服務註冊方式請參閱 WebApi 專案的 `Program.cs`。

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
