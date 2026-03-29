using CloudflareAI.Models;
using CloudflareAI.Options;
using CloudflareAI.Services;
using System.Net;

namespace CloudflareAI.Tests;

public sealed class CloudflareApiServiceBaseTests
{
    [Fact]
    public void ToQueryString_FormatsExpectedPairs()
    {
        var query = CloudflareApiServiceBase.ToQueryString(
            new ModelSearchRequest(
                Author: null,
                HideExperimental: null,
                Page: null,
                PerPage: 10,
                Search: "llama 3",
                Source: null,
                Task: null));

        Assert.Equal("?per_page=10&search=llama%203", query);
    }

    [Fact]
    public async Task GetAsync_ThrowsCloudflareApiException_ForErrorResponses()
    {
        var service = new TestApiService(CreateClient((request, _) =>
        {
            return Task.FromResult(
                TestHttpMessageHandler.Json(
                    HttpStatusCode.BadRequest,
                    """
                    {
                      "success": false,
                      "errors": [
                        {
                          "code": 1000,
                          "message": "invalid request"
                        }
                      ],
                      "messages": [],
                      "result": null
                    }
                    """));
        }));

        var exception = await Assert.ThrowsAsync<CloudflareApiException>(
            () => service.GetAsync<object>("/ai/run/model", CancellationToken.None).AsTask());

        Assert.Equal(HttpStatusCode.BadRequest, exception.StatusCode);
        Assert.Contains("invalid request", exception.Message);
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

    private sealed class TestApiService : CloudflareApiServiceBase
    {
        public TestApiService(CloudflareClient client)
            : base(client)
        {
        }

        public ValueTask<T> GetAsync<T>(string relativePath, CancellationToken cancellationToken)
        {
            return base.GetAsync<T>(relativePath, cancellationToken);
        }
    }
}
