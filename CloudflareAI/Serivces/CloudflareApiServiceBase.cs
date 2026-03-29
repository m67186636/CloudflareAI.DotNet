using CloudflareAI.Models;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace CloudflareAI.Serivces;

internal abstract class CloudflareApiServiceBase
{
    protected static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };
    protected IServiceProvider ServiceProvider { get; }
    protected ICloudflareClientFactory CloudflareClientFactory { get; }
    protected CloudflareClient Client =>CloudflareClientFactory.GetClient();
    protected CloudflareApiServiceBase(IServiceProvider serviceProvider)
    {
        ServiceProvider = serviceProvider;
        CloudflareClientFactory = GetRequiredService<ICloudflareClientFactory>();
    }
    protected TService GetRequiredService<TService>()where TService:notnull => ServiceProvider.GetRequiredService<TService>();


    protected async ValueTask<T> PostAsync<T>(string relativePath, object request, CancellationToken cancellationToken)
    {
        var url = Client.GetPath(relativePath);
        var requestMessage = new HttpRequestMessage(HttpMethod.Post, url) { 
            Content=JsonContent.Create(request,options:SerializerOptions)
        };
        var responseMessage = await Client.SendAsync(requestMessage, cancellationToken);
        responseMessage.EnsureSuccessStatusCode();
        var body = await responseMessage.Content.ReadAsStringAsync(cancellationToken);
        var response = JsonSerializer.Deserialize<CloudflareResponse<T>>(body);
        if (response is null)
            throw new JsonException("Failed to deserialize the response.");
        if (response.Success)
            return response.Result;
        throw new CloudflareErrorException(response.Errors ?? []);
    }

    protected async ValueTask<T> GetAsync<T>(string relativePath, CancellationToken cancellationToken, object? request = null)
    {
        var url = Client.GetPath(relativePath);
        if (request is { })
            url += ToQueryString(request);
        var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
        var responseMessage = await Client.SendAsync(requestMessage, cancellationToken);
        responseMessage.EnsureSuccessStatusCode();
        var body = await responseMessage.Content.ReadAsStringAsync(cancellationToken);
        var response = JsonSerializer.Deserialize<CloudflareResponse<T>>(body);
        if (response is null)
            throw new JsonException("Failed to deserialize the response.");
        if (response.Success)
            return response.Result;
        throw new CloudflareErrorException(response.Errors ?? []);
    }

    public static string ToQueryString(object value)
    {

        var node = JsonSerializer.SerializeToNode(value);
        if (node is not JsonObject obj || obj.Count == 0)
            return string.Empty;
        var list = new List<string>();
        foreach (var kv in obj)
        {
            if (kv.Value is null) continue;
            list.Add($"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value.ToString())}");
        }
        return list.Count > 0 ? "?" + string.Join("&", list) : string.Empty;
    }
}
