using CloudflareAI.Options;
using CloudflareAI.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CloudflareAI;

/// <summary>
/// 注册 Cloudflare AI 服务，并从环境变量或本地认证文件解析凭据。
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// 将 Cloudflare AI 客户端及相关服务添加到依赖注入容器。
    /// </summary>
    /// <param name="services">目标服务集合。</param>
    /// <param name="configureOptions">
    /// 可选回调，用于覆盖从环境变量或认证文件解析出的配置值。
    /// </param>
    public static IServiceCollection AddCloudflareAI(
        this IServiceCollection services,
        Action<CloudflareOptions>? configureOptions = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton<ICloudflareCredentialsResolver, CloudflareCredentialsResolver>();

        services
            .AddOptions<CloudflareOptions>()
            .Configure<ICloudflareCredentialsResolver>((options, resolver) =>
            {
                resolver.Resolve().ApplyTo(options);
                configureOptions?.Invoke(options);
                options.Validate();
            });

        services.AddHttpClient<CloudflareClient>((serviceProvider, httpClient) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<CloudflareOptions>>().Value;
            CloudflareClient.ConfigureHttpClient(httpClient, options);
        });

        services.AddTransient<IModelService, ModelService>();
        services.AddTransient<IRunService, RunService>();

        return services;
    }
}

internal interface ICloudflareCredentialsResolver
{
    ResolvedCloudflareCredentials Resolve();
}

internal sealed class CloudflareCredentialsResolver : ICloudflareCredentialsResolver
{
    internal const string AccountIdEnvironmentVariable = "CLOUDFLARE_ACCOUNT_ID";
    internal const string ApiTokenEnvironmentVariable = "CLOUDFLARE_API_TOKEN";
    internal const string AuthEmailEnvironmentVariable = "CLOUDFLARE_AUTH_EMAIL";
    internal const string AuthKeyEnvironmentVariable = "CLOUDFLARE_AUTH_KEY";
    internal const string AuthDirectoryName = ".cloudflare";
    internal const string AuthFileName = "auth.json";

    private static readonly JsonSerializerOptions AuthFileSerializerOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public ResolvedCloudflareCredentials Resolve()
    {
        var userProfilePath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var environmentCredentials = ReadFromEnvironment();

        if (environmentCredentials.IsComplete)
        {
            PersistAuthFileIfMissing(userProfilePath, environmentCredentials);
            return environmentCredentials;
        }

        var fileCredentials = ReadFromAuthFile(userProfilePath);
        if (fileCredentials.IsComplete)
        {
            fileCredentials.ApplyToEnvironment();
            return fileCredentials;
        }

        throw new InvalidOperationException(
            "Cloudflare 认证信息未配置。请通过环境变量或 ~/.cloudflare/auth.json 提供 CLOUDFLARE_ACCOUNT_ID 和认证信息（CLOUDFLARE_API_TOKEN 或 CLOUDFLARE_AUTH_EMAIL + CLOUDFLARE_AUTH_KEY）。");
    }

    internal static ResolvedCloudflareCredentials ReadFromEnvironment()
    {
        return new ResolvedCloudflareCredentials(
            Environment.GetEnvironmentVariable(AccountIdEnvironmentVariable),
            Environment.GetEnvironmentVariable(ApiTokenEnvironmentVariable),
            Environment.GetEnvironmentVariable(AuthEmailEnvironmentVariable),
            Environment.GetEnvironmentVariable(AuthKeyEnvironmentVariable));
    }

    internal static ResolvedCloudflareCredentials ReadFromAuthFile(string userProfilePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userProfilePath);

        var authFilePath = GetAuthFilePath(userProfilePath);
        if (!File.Exists(authFilePath))
        {
            return ResolvedCloudflareCredentials.Empty;
        }

        var authFile = JsonSerializer.Deserialize<CloudflareAuthFileDto>(
            File.ReadAllText(authFilePath),
            AuthFileSerializerOptions);

        if (authFile is null)
        {
            return ResolvedCloudflareCredentials.Empty;
        }

        return new ResolvedCloudflareCredentials(
            authFile.AccountId,
            authFile.ApiToken,
            authFile.AuthEmail,
            authFile.AuthKey);
    }

    internal static void PersistAuthFileIfMissing(string userProfilePath, ResolvedCloudflareCredentials credentials)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userProfilePath);

        if (!credentials.HasAnyValue)
        {
            return;
        }

        var authDirectoryPath = Path.Combine(userProfilePath, AuthDirectoryName);
        var authFilePath = Path.Combine(authDirectoryPath, AuthFileName);

        if (File.Exists(authFilePath))
        {
            return;
        }

        Directory.CreateDirectory(authDirectoryPath);

        var authFile = new CloudflareAuthFileDto(
            credentials.AccountId!,
            credentials.ApiToken,
            credentials.AuthEmail,
            credentials.AuthKey);

        var json = JsonSerializer.Serialize(authFile, AuthFileSerializerOptions);
        File.WriteAllText(authFilePath, json);
    }

    internal static string GetAuthFilePath(string userProfilePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userProfilePath);
        return Path.Combine(userProfilePath, AuthDirectoryName, AuthFileName);
    }
}

internal readonly record struct ResolvedCloudflareCredentials(
    string? AccountId,
    string? ApiToken,
    string? AuthEmail,
    string? AuthKey)
{
    public static ResolvedCloudflareCredentials Empty => new();

    public bool HasAnyValue =>
        !string.IsNullOrWhiteSpace(AccountId) ||
        !string.IsNullOrWhiteSpace(ApiToken) ||
        !string.IsNullOrWhiteSpace(AuthEmail) ||
        !string.IsNullOrWhiteSpace(AuthKey);

    public bool IsComplete =>
        !string.IsNullOrWhiteSpace(AccountId) &&
        (
            !string.IsNullOrWhiteSpace(ApiToken) ||
            (!string.IsNullOrWhiteSpace(AuthEmail) && !string.IsNullOrWhiteSpace(AuthKey))
        );

    public void ApplyTo(CloudflareOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        options.AccountId = AccountId!;

        if (!string.IsNullOrWhiteSpace(ApiToken))
        {
            options.UseTokenAuth(ApiToken);
            return;
        }

        options.UseEmailAuth(AuthEmail!, AuthKey!);
    }

    public void ApplyToEnvironment()
    {
        SetIfMissing(CloudflareCredentialsResolver.AccountIdEnvironmentVariable, AccountId);
        SetIfMissing(CloudflareCredentialsResolver.ApiTokenEnvironmentVariable, ApiToken);
        SetIfMissing(CloudflareCredentialsResolver.AuthEmailEnvironmentVariable, AuthEmail);
        SetIfMissing(CloudflareCredentialsResolver.AuthKeyEnvironmentVariable, AuthKey);
    }

    private static void SetIfMissing(string variableName, string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(variableName)))
        {
            return;
        }

        Environment.SetEnvironmentVariable(variableName, value);
    }
}

internal sealed record class CloudflareAuthFileDto(
    [property: JsonPropertyName("account_id")] string AccountId,
    [property: JsonPropertyName("api_token")] string? ApiToken,
    [property: JsonPropertyName("auth_email")] string? AuthEmail,
    [property: JsonPropertyName("auth_key")] string? AuthKey);
