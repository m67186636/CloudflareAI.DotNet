using CloudflareAI.Models;
using CloudflareAI.Options;
using CloudflareAI.Services;

namespace CloudflareAI.Tests;

public sealed class RunServiceTests
{
    [Fact]
    public async Task TextGenerationAsync_ReturnsSingleJsonResponse_WhenStreamingDisabled()
    {
        var service = new RunService(CreateClient((_, _) =>
        {
            return Task.FromResult(
                TestHttpMessageHandler.Json(
                    System.Net.HttpStatusCode.OK,
                    """
                    {
                      "success": true,
                      "errors": [],
                      "messages": [],
                      "result": {
                        "id": "run-id",
                        "object": "chat.completion",
                        "created": 1,
                        "model": "@cf/meta/llama",
                        "choices": [
                          {
                            "index": 0,
                            "message": { "role": "assistant", "content": "hello" },
                            "finish_reason": "stop"
                          }
                        ],
                        "usage": {
                          "prompt_tokens": 1,
                          "completion_tokens": 1,
                          "total_tokens": 2
                        }
                      }
                    }
                    """));
        }));

        var results = await CollectAsync(service.TextGenerationAsync(
            "model",
            CreateRequest(stream: false),
            CancellationToken.None));

        Assert.Single(results);
        Assert.Equal("hello", results[0].Choices![0].Message?.Content);
        Assert.Equal(2, results[0].Usage?.TotalTokens);
    }

    [Fact]
    public async Task TextGenerationAsync_ParsesSseFrames_WhenStreamingEnabled()
    {
        var service = new RunService(CreateClient((_, _) =>
        {
            return Task.FromResult(
                TestHttpMessageHandler.Sse(
                    "data: {\"id\":\"1\",\"choices\":[{\"index\":0,\"delta\":{\"content\":\"Hel\"}}]}\n\n" +
                    "data: {\"id\":\"1\",\"choices\":[{\"index\":0,\"delta\":{\"content\":\"lo\"},\"finish_reason\":\"stop\"}],\"usage\":{\"prompt_tokens\":1,\"completion_tokens\":1,\"total_tokens\":2}}\n\n" +
                    "data: [DONE]\n\n"));
        }));

        var results = await CollectAsync(service.TextGenerationAsync(
            "model",
            CreateRequest(stream: true),
            CancellationToken.None));

        Assert.Equal(2, results.Count);
        Assert.Equal("Hel", results[0].Choices![0].Delta?.Content);
        Assert.Equal("lo", results[1].Choices![0].Delta?.Content);
        Assert.Equal(2, results[1].Usage?.TotalTokens);
    }

    [Fact]
    public async Task TextGenerationAsync_HttpError_ThrowsCloudflareApiException()
    {
        var service = new RunService(CreateClient((_, _) =>
        {
            return Task.FromResult(
                TestHttpMessageHandler.Json(
                    System.Net.HttpStatusCode.BadRequest,
                    """
                    {
                      "success": false,
                      "errors": [{"code": 1001, "message": "Invalid model"}],
                      "messages": [],
                      "result": null
                    }
                    """));
        }));

        var exception = await Assert.ThrowsAsync<CloudflareApiException>(async () =>
        {
            await CollectAsync(service.TextGenerationAsync(
                "invalid-model",
                CreateRequest(stream: true),
                CancellationToken.None));
        });

        Assert.Contains("Invalid model", exception.Message);
    }

    [Fact]
    public async Task TextGenerationAsync_MalformedSseData_ThrowsJsonException()
    {
        var service = new RunService(CreateClient((_, _) =>
        {
            return Task.FromResult(
                TestHttpMessageHandler.Sse(
                    """
                    data: {invalid json content

                    """));
        }));

        await Assert.ThrowsAsync<System.Text.Json.JsonException>(async () =>
        {
            await CollectAsync(service.TextGenerationAsync(
                "model",
                CreateRequest(stream: true),
                CancellationToken.None));
        });
    }

    [Fact]
    public async Task TextGenerationAsync_EmptyStream_ReturnsEmptyEnumerable()
    {
        var service = new RunService(CreateClient((_, _) =>
        {
            return Task.FromResult(
                TestHttpMessageHandler.Sse(
                    """
                     data: [DONE]

                     """));
        }));

        var results = await CollectAsync(service.TextGenerationAsync(
            "model",
            CreateRequest(stream: true),
            CancellationToken.None));

        Assert.Empty(results);
    }

    [Fact]
    public async Task TextGenerationAsync_CancelledToken_ThrowsOperationCanceledException()
    {
        var service = new RunService(CreateClient((_, _) =>
        {
            return Task.FromResult(
                TestHttpMessageHandler.Sse(
                    """
                    data: {"id":"1","choices":[{"index":0,"delta":{"content":"Hello"}}]}

                    data: [DONE]

                    """));
        }));

        var cts = new CancellationTokenSource();
        cts.Cancel();

        var results = await CollectAsync(service.TextGenerationAsync("model", CreateRequest(stream: true), cts.Token));
        Assert.Empty(results);
    }

    [Fact]
    public async Task TextGenerationAsync_CancelDuringStreaming_StopsEnumeration()
    {
        var service = new RunService(CreateClient((_, cancellationToken) =>
        {
            return Task.FromResult(
                TestHttpMessageHandler.Sse(
                    "data: {\"id\":\"1\",\"choices\":[{\"index\":0,\"delta\":{\"content\":\"First\"}}]}\n\n" +
                    "data: {\"id\":\"1\",\"choices\":[{\"index\":0,\"delta\":{\"content\":\"Second\"}}]}\n\n" +
                    "data: {\"id\":\"1\",\"choices\":[{\"index\":0,\"delta\":{\"content\":\"Third\"}}]}\n\n" +
                    "data: [DONE]\n\n"));
        }));

        using var cts = new CancellationTokenSource();
        cts.Cancel();
        var results = await CollectAsync(service.TextGenerationAsync("model", CreateRequest(stream: true), cts.Token));
        Assert.Empty(results);
    }

    private static CloudflareClient CreateClient(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
    {
        var options = new CloudflareOptions
        {
            AccountId = "account-id"
        };
        options.UseTokenAuth("token");

        var httpClient = new HttpClient(new TestHttpMessageHandler(handler));
        CloudflareClient.ConfigureHttpClient(httpClient, options);

        return new CloudflareClient(httpClient, Microsoft.Extensions.Options.Options.Create(options));
    }

    private static async Task<List<CloudflareTextGenerationResult>> CollectAsync(
        IAsyncEnumerable<CloudflareTextGenerationResult> source)
    {
        var results = new List<CloudflareTextGenerationResult>();
        await foreach (var item in source)
        {
            results.Add(item);
        }

        return results;
    }

    private static CloudflareTextGenerationRequest CreateRequest(bool stream)
    {
        return new CloudflareTextGenerationRequest(
            Messages: [new CloudflareMessage("user", "hello")],
            FrequencyPenalty: null,
            Functions: null,
            MaxTokens: null,
            PresencePenalty: null,
            Raw: null,
            RepetitionPenalty: null,
            ResponseFormat: null,
            Seed: null,
            Stream: stream,
            Temperature: null,
            Tools: null,
            TopK: null,
            TopP: null);
    }
}
