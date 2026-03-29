# CloudflareAI.DotNet

中文 | [English](#english)

`CloudflareAI.DotNet` 是一个面向 Cloudflare Workers AI 的轻量 .NET SDK，提供模型检索、文本生成和 SSE 流式输出能力，并附带一个控制台 Demo。

## 项目结构

- `CloudflareAI/`：SDK 类库，包含配置、鉴权、模型 DTO 和 API 服务实现。
- `CloudflareAI.Demo/`：控制台示例程序，演示模型发现与文本生成。
- `CloudflareAI.Tests/`：单元测试，覆盖配置解析、模型映射、错误处理和流式响应解析。

## 目标框架

- 类库：`net8.0`、`net9.0`、`net10.0`
- Demo 与测试：`net8.0`

## 快速开始

先准备环境变量：

```powershell
$env:CLOUDFLARE_ACCOUNT_ID = "your-account-id"
$env:CLOUDFLARE_API_TOKEN = "your-api-token"
$env:CLOUDFLARE_MODEL = "@cf/meta/llama-3.3-70b-instruct-fp8-fast"
$env:DOTNET_CLI_HOME = "$PWD\.dotnet-home"
```

如果不使用 Token，也可以提供：

```powershell
$env:CLOUDFLARE_AUTH_EMAIL = "your-email"
$env:CLOUDFLARE_AUTH_KEY = "your-auth-key"
```

SDK 会优先读取环境变量；若本地不存在 `%USERPROFILE%\.cloudflare\auth.json`，会自动写入一份本地认证文件，方便后续使用。

## 构建与测试

```powershell
dotnet restore CloudflareAI.slnx
dotnet build CloudflareAI.slnx
dotnet test CloudflareAI.slnx
```

运行单个测试：

```powershell
dotnet test CloudflareAI.slnx --filter "FullyQualifiedName~RunServiceTests.TextGenerationAsync_ParsesSseFrames_WhenStreamingEnabled"
```

## 运行 Demo

```powershell
dotnet run --project .\CloudflareAI.Demo\CloudflareAI.Demo.csproj
```

`CloudflareAI.Demo` 会优先使用 `CLOUDFLARE_MODEL` 指定的模型；未指定时，会自动选择一个支持函数调用且上下文窗口较大的文本模型。

## 类库使用示例

```csharp
using CloudflareAI;
using CloudflareAI.Models;
using CloudflareAI.Services;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddCloudflareAI();

await using var provider = services.BuildServiceProvider();
var runService = provider.GetRequiredService<IRunService>();

await foreach (var chunk in runService.TextGenerationAsync(
    "@cf/meta/llama-3.3-70b-instruct-fp8-fast",
    new CloudflareTextGenerationRequest(
        Messages:
        [
            new CloudflareMessage("system", "You are a helpful assistant."),
            new CloudflareMessage("user", "Give me a short introduction to Workers AI.")
        ],
        FrequencyPenalty: null,
        Functions: null,
        MaxTokens: null,
        PresencePenalty: null,
        Raw: null,
        RepetitionPenalty: null,
        ResponseFormat: null,
        Seed: null,
        Stream: true,
        Temperature: null,
        Tools: null,
        TopK: null,
        TopP: null),
    CancellationToken.None))
{
    foreach (var choice in chunk.Choices ?? [])
    {
        Console.Write(choice.Delta?.Content ?? choice.Message?.Content);
    }
}
```

## 设计说明

- 使用 `HttpClientFactory` 管理底层连接，避免手动维护 `HttpClient` 生命周期。
- 普通 JSON 响应和 Cloudflare 错误响应统一走同一套解析逻辑。
- 模型元数据映射对未知任务类型和未知属性保持前向兼容，不会因为 Cloudflare 新增字段而直接崩溃。
- SSE 按事件块解析，兼容多帧输出和 `[DONE]` 结束标记。

## English

`CloudflareAI.DotNet` is a lightweight .NET SDK for Cloudflare Workers AI, providing model discovery, text generation, and SSE streaming support, with a console demo included.

### Project layout

- `CloudflareAI/`: SDK library with configuration, authentication, DTOs, and API services.
- `CloudflareAI.Demo/`: console host demonstrating model discovery and text generation.
- `CloudflareAI.Tests/`: unit tests covering configuration, model mapping, error handling, and streaming response parsing.

### Target frameworks

- Library: `net8.0`, `net9.0`, `net10.0`
- Demo and tests: `net8.0`

### Quick start

Set environment variables:

```powershell
$env:CLOUDFLARE_ACCOUNT_ID = "your-account-id"
$env:CLOUDFLARE_API_TOKEN = "your-api-token"
$env:CLOUDFLARE_MODEL = "@cf/meta/llama-3.3-70b-instruct-fp8-fast"
$env:DOTNET_CLI_HOME = "$PWD\.dotnet-home"
```

Or use email/key auth:

```powershell
$env:CLOUDFLARE_AUTH_EMAIL = "your-email"
$env:CLOUDFLARE_AUTH_KEY = "your-auth-key"
```

The SDK prioritizes environment variables. If `%USERPROFILE%\.cloudflare\auth.json` does not exist, it writes a local auth file automatically.

### Build and test

```powershell
dotnet restore CloudflareAI.slnx
dotnet build CloudflareAI.slnx
dotnet test CloudflareAI.slnx
```

Run a single test:

```powershell
dotnet test CloudflareAI.slnx --filter "FullyQualifiedName~RunServiceTests.TextGenerationAsync_ParsesSseFrames_WhenStreamingEnabled"
```

### Run demo

```powershell
dotnet run --project .\CloudflareAI.Demo\CloudflareAI.Demo.csproj
```

`CloudflareAI.Demo` uses `CLOUDFLARE_MODEL` first. If not set, it auto-selects a text model that supports function calling and has a larger context window.
