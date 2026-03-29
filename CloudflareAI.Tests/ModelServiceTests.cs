using CloudflareAI.Models;
using CloudflareAI.Options;
using CloudflareAI.Services;

namespace CloudflareAI.Tests;

public sealed class ModelServiceTests
{
#pragma warning disable CS0618
    [Fact]
    public async Task SearchAsync_MapsKnownModels_AndPreservesUnknownData()
    {
        var service = new ModelService(CreateClient((request, _) =>
        {
            Assert.Contains("/ai/models/search", request.RequestUri!.ToString(), StringComparison.Ordinal);

            return Task.FromResult(
                TestHttpMessageHandler.Json(
                    System.Net.HttpStatusCode.OK,
                    """
                    {
                      "success": true,
                      "errors": [],
                      "messages": [],
                      "result": [
                        {
                          "id": "11111111-1111-1111-1111-111111111111",
                          "source": 1,
                          "name": "@cf/meta/llama",
                          "description": "text model",
                          "task": { "id": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa", "name": "Text Generation", "description": null },
                          "created_at": "2025-01-01 00:00:00.000",
                          "tags": ["text"],
                          "properties": [
                            { "property_id": "context_window", "value": 8192 },
                            { "property_id": "function_calling", "value": true },
                            { "property_id": "mystery_flag", "value": { "enabled": true } }
                          ]
                        },
                        {
                          "id": "22222222-2222-2222-2222-222222222222",
                          "source": 1,
                          "name": "@cf/meta/custom",
                          "description": "future model",
                          "task": { "id": "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb", "name": "New Task", "description": null },
                          "created_at": "2025-01-01 00:00:00.000",
                          "tags": [],
                          "properties": []
                        }
                      ]
                    }
                    """));
        }));

        var results = await service.SearchAsync(CreateSearchRequest(), CancellationToken.None);

        var typedModel = Assert.IsType<CloudflareTextGenerationModel>(results.First());
        Assert.Equal(8192, typedModel.ContextWindow);
        Assert.True(typedModel.FunctionCalling);
        Assert.True(typedModel.AdditionalProperties.ContainsKey("mystery_flag"));

        var unknownModel = Assert.IsType<CloudflareUnknownModel>(results.Last());
        Assert.Equal(ModelType.Unknown, unknownModel.Type);
        Assert.Equal("New Task", unknownModel.TaskName);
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

    [Fact]
    public async Task SearchAsync_UsesFallbackAdditionalProperties_WhenPropertyBindingFails()
    {
        var service = new ModelService(CreateClient((_, _) =>
        {
            return Task.FromResult(
                TestHttpMessageHandler.Json(
                    System.Net.HttpStatusCode.OK,
                    """
                    {
                      "success": true,
                      "errors": [],
                      "messages": [],
                      "result": [
                        {
                          "id": "33333333-3333-3333-3333-333333333333",
                          "source": 1,
                          "name": "@cf/meta/llama",
                          "description": "text model",
                          "task": { "id": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa", "name": "Text Generation", "description": null },
                          "created_at": "2025-01-01 00:00:00.000",
                          "tags": ["text"],
                          "properties": [
                            { "property_id": "context_window", "value": "not-an-int" }
                          ]
                        }
                      ]
                    }
                    """));
        }));

        var results = await service.SearchAsync(CreateSearchRequest(), CancellationToken.None);
        var model = Assert.IsType<CloudflareTextGenerationModel>(Assert.Single(results));

        Assert.True(model.AdditionalProperties.ContainsKey("context_window"));
    }

    [Fact]
    public async Task SearchAsync_BackwardCompatibleRequest_WorksWithObsoleteType()
    {
        var service = new ModelService(CreateClient((request, _) =>
        {
            Assert.Contains("per_page=5", request.RequestUri!.Query, StringComparison.Ordinal);
            return Task.FromResult(
                TestHttpMessageHandler.Json(
                    System.Net.HttpStatusCode.OK,
                    """
                    {
                      "success": true,
                      "errors": [],
                      "messages": [],
                      "result": []
                    }
                    """));
        }));

        var legacyRequest = new ModelSearchRequeset(
            Author: null,
            HideExperimental: null,
            Page: null,
            PerPage: 5,
            Search: null,
            Source: null,
            Task: null);

        var results = await service.SearchAsync(legacyRequest, CancellationToken.None);
        Assert.Empty(results);
    }

    private static ModelSearchRequest CreateSearchRequest()
    {
        return new ModelSearchRequest(
            Author: null,
            HideExperimental: null,
            Page: null,
            PerPage: null,
            Search: null,
            Source: null,
            Task: null);
    }
#pragma warning restore CS0618
}
