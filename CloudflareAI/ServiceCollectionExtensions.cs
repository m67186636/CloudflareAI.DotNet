using CloudflareAI.Options;
using CloudflareAI.Serivces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CloudflareAI;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCloudflareAI(this IServiceCollection services)
    {
        //TODO：从环境变量和配置文件中读取认证信息，并设置到环境变量中，供CloudflareClientFactory使用。
        //如果环境变量中已经存在认证信息，则优先使用环境变量中的认证信息。且判断配置文件是否存在，如果不存在则试用环境变量中的认证信息生成。。
        //环境变量优先级高于配置文件，如果环境变量中已经存在认证信息，则不需要从配置文件中读取认证信息。
        //如果环境变量中不存在认证信息，则从配置文件中读取认证信息。
        //如果配置文件也不存在认证信息，则执行一个方法(默认报错，如果是控制台应用则使用控制台进行交互配置)。
        var accountId = Environment.GetEnvironmentVariable("CLOUDFLARE_ACCOUNT_ID");

        var apiToken = Environment.GetEnvironmentVariable("CLOUDFLARE_API_TOKEN");
        var authEmail = Environment.GetEnvironmentVariable("CLOUDFLARE_AUTH_EMAIL");
        var authKey = Environment.GetEnvironmentVariable("CLOUDFLARE_AUTH_KEY");


        var environmentDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".cloudflare");
        if (!Directory.Exists(environmentDirectory))
            Directory.CreateDirectory(environmentDirectory);
        var authFilePath = Path.Combine(environmentDirectory, "auth.json");

        // 如果环境变量存在且 auth.json 不存在，则创建 auth.json
        if ((!string.IsNullOrWhiteSpace(accountId) ||
             !string.IsNullOrWhiteSpace(apiToken) ||
             !string.IsNullOrWhiteSpace(authEmail) ||
             !string.IsNullOrWhiteSpace(authKey))
            && !File.Exists(authFilePath))
        {
            var data = new CloudflareAuthFileDto(accountId!, apiToken, authEmail, authKey);
            var json = JsonSerializer.Serialize(data);
            File.WriteAllText(authFilePath, json);
        }



        // 如果环境变量不存在，则尝试从 auth.json 读取
        if (string.IsNullOrWhiteSpace(accountId) ||
            (string.IsNullOrWhiteSpace(apiToken) && (string.IsNullOrWhiteSpace(authEmail) || string.IsNullOrWhiteSpace(authKey))))
        {
            if (File.Exists(authFilePath))
            {
                var json = File.ReadAllText(authFilePath);
                var cloudflareAuth = JsonSerializer.Deserialize<CloudflareAuthFileDto>(json);
                if (string.IsNullOrWhiteSpace(accountId))
                    Environment.SetEnvironmentVariable("CLOUDFLARE_ACCOUNT_ID", accountId = cloudflareAuth.AccountId);
                if (string.IsNullOrWhiteSpace(apiToken) && !string.IsNullOrWhiteSpace(cloudflareAuth.ApiToken))
                    Environment.SetEnvironmentVariable("CLOUDFLARE_API_TOKEN", apiToken = cloudflareAuth.ApiToken);
                if (string.IsNullOrWhiteSpace(authEmail) && string.IsNullOrWhiteSpace(cloudflareAuth.AuthEmail))
                    Environment.SetEnvironmentVariable("CLOUDFLARE_AUTH_EMAIL", authEmail = cloudflareAuth.AuthEmail);
                if (string.IsNullOrWhiteSpace(authKey) && string.IsNullOrWhiteSpace(cloudflareAuth.AuthKey))
                    Environment.SetEnvironmentVariable("CLOUDFLARE_AUTH_KEY", authKey = cloudflareAuth.AuthKey);
            }
            else
            {
                throw new InvalidOperationException("Cloudflare 认证信息未配置。请通过环境变量或 ~/.cloudflare/auth.json 提供 CLOUDFLARE_ACCOUNT_ID 和认证信息（CLOUDFLARE_API_TOKEN 或 CLOUDFLARE_AUTH_EMAIL + CLOUDFLARE_AUTH_KEY）。");
            }
        }








        services.Configure<CloudflareOptions>(options =>
        {
            options.AccountId=accountId;
            if (!string.IsNullOrWhiteSpace(apiToken))
            {
                options.UseTokenAuth(apiToken);
            }

            if (!string.IsNullOrWhiteSpace(authEmail) && !string.IsNullOrWhiteSpace(authKey))
            {
                options.UseEmailAuth(authEmail, authKey);
            }
        });
        services.AddSingleton<ICloudflareClientFactory, CloudflareClientFactory>()
            .AddTransient<IModelService, ModelService>()
            .AddTransient<IRunService, RunService>();


        return services;
    }
}
internal record struct CloudflareAuthFileDto(
    [property:JsonPropertyName("account_id")]string AccountId,
    [property:JsonPropertyName("api_token")]string? ApiToken,
    [property:JsonPropertyName("auth_email")]string? AuthEmail,
    [property:JsonPropertyName("auth_key")]string? AuthKey
    );
