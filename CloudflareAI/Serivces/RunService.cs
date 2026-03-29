using CloudflareAI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace CloudflareAI.Serivces;

public interface IRunService
{
    IAsyncEnumerable<CloudflareTextGenerationResult> TextGenerationAsync(string model, CloudflareTextGenerationRequest request, CancellationToken cancellationToken);
}
internal class RunService : CloudflareApiServiceBase, IRunService
{
    public RunService(IServiceProvider serviceProvider) : base(serviceProvider)
    {
    }

    public async IAsyncEnumerable<CloudflareTextGenerationResult> TextGenerationAsync(
        string model,
        CloudflareTextGenerationRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        if (request.Stream == true)
        {
            var result = StreamEventPostAsync<CloudflareTextGenerationResult>($"/ai/run/{model}", request, cancellationToken).ConfigureAwait(false);
            await foreach (var item in result.WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                yield return item;
            }
        }
        else
        {
            var result = await PostAsync<CloudflareTextGenerationResult>($"/ai/run/{model}", request, cancellationToken).ConfigureAwait(false);
            yield return result;
        }
    }

    private async IAsyncEnumerable<T> StreamEventPostAsync<T>(string relativePath, CloudflareTextGenerationRequest request, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var url = Client.GetPath(relativePath);
        var requestMessage = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(request, options: SerializerOptions)
        };
        var responseMessage = await Client.SendAsync(requestMessage, cancellationToken);
        responseMessage.EnsureSuccessStatusCode();


        using var stream = await responseMessage.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream);

        while (!reader.EndOfStream && !cancellationToken.IsCancellationRequested)
        {
            var line = await reader.ReadLineAsync();
            if (line == null)
                break;

            // 跳过注释或空行
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith(":"))
                continue;

            // 只处理data:开头的行
            if (line.StartsWith("data:"))
            {
                var data = line.Substring(5).Trim();
                if (string.IsNullOrEmpty(data)|| "[DONE]".Equals(data))
                    continue;
                T? obj = default;
                var _yield = false;
                try
                {
                    obj = JsonSerializer.Deserialize<T>(data, SerializerOptions);
                    _yield=true;
                }
                catch (Exception e)
                {
                    Console.WriteLine();
                }
                if (_yield&&obj is not null)
                    yield return obj;
            }
        }
    }
}
