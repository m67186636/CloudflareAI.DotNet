# Cloudflare AI .NET Demo

这个 solution 包含两个项目:

- `Cloudflare.Ai`: 调用 Cloudflare API 中 AI 接口的类库
- `Cloudflare.Ai.Demo`: 控制台示例程序

## 目录结构

- `CloudflareAiNet.slnx`
- `Cloudflare.Ai/`
- `Cloudflare.Ai.Demo/`

## 文档对齐说明

当前文本生成模型按 Cloudflare Workers AI 文档建模，返回值兼容以下结构:

- 普通 JSON 输出: `response`、`usage`、`tool_calls`
- 异步 JSON 输出: `request_id`
- 流式输出: `text/event-stream` SSE

参考文档:

- Cloudflare API `run`: https://developers.cloudflare.com/api/resources/ai/methods/run/
- 具体文本模型输出和 `stream` 参数示例: https://developers.cloudflare.com/workers-ai/models/llama-3.3-70b-instruct-fp8-fast/

## 支持的调用方式

- `RunModelAsync<TRequest, TResponse>`: 通用泛型调用
- `GenerateTextAsync(...)`: 文本生成 JSON 调用
- `StreamTextGenerationAsync(...)`: 文本生成 SSE 流式调用

## 运行 Demo

先设置环境变量:

```powershell
$env:CLOUDFLARE_ACCOUNT_ID="your-account-id"
$env:CLOUDFLARE_API_TOKEN="your-api-token"
$env:CLOUDFLARE_MODEL="@cf/meta/llama-3.3-70b-instruct-fp8-fast"
$env:DOTNET_CLI_HOME="C:\Temp\cf-ai-net\.dotnet-home"
```

普通调用:

```powershell
dotnet run --project .\Cloudflare.Ai.Demo -- "给我一句话说明 Cloudflare AI 的用途"
```

流式调用:

```powershell
dotnet run --project .\Cloudflare.Ai.Demo -- --stream "用三句话介绍 Workers AI"
```

## 类库示例

```csharp
using Cloudflare.Ai;

var options = new CloudflareAiOptions
{
    AccountId = "your-account-id",
    ApiToken = "your-api-token"
};

using var client = new CloudflareAiClient(options);

var response = await client.GenerateTextAsync(
    "@cf/meta/llama-3.3-70b-instruct-fp8-fast",
    new TextGenerationRequest
    {
        Messages =
        [
            new ChatMessage { Role = "user", Content = "Hello from .NET" }
        ]
    });

Console.WriteLine(response.Result?.Response);
Console.WriteLine(response.Result?.Usage?.TotalTokens);

await foreach (var chunk in client.StreamTextGenerationAsync(
    "@cf/meta/llama-3.3-70b-instruct-fp8-fast",
    new TextGenerationRequest
    {
        Messages =
        [
            new ChatMessage { Role = "user", Content = "Stream a short answer" }
        ]
    }))
{
    if (!chunk.IsDone && chunk.Result?.Response is { } text)
    {
        Console.Write(text);
    }
}
```
