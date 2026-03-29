using CloudflareAI.Options;

namespace CloudflareAI.Tests;

public sealed class CloudflareCredentialsResolverTests
{
    [Fact]
    public void ReadFromAuthFile_ReturnsCredentials_WhenFileExists()
    {
        var userProfilePath = CreateTemporaryDirectory();

        try
        {
            var authDirectory = Path.Combine(userProfilePath, CloudflareCredentialsResolver.AuthDirectoryName);
            Directory.CreateDirectory(authDirectory);

            File.WriteAllText(
                Path.Combine(authDirectory, CloudflareCredentialsResolver.AuthFileName),
                """
                {
                  "account_id": "account-id",
                  "api_token": "token"
                }
                """);

            var credentials = CloudflareCredentialsResolver.ReadFromAuthFile(userProfilePath);

            Assert.True(credentials.IsComplete);
            Assert.Equal("account-id", credentials.AccountId);
            Assert.Equal("token", credentials.ApiToken);
        }
        finally
        {
            Directory.Delete(userProfilePath, recursive: true);
        }
    }

    [Fact]
    public void PersistAuthFileIfMissing_WritesExpectedAuthFile()
    {
        var userProfilePath = CreateTemporaryDirectory();

        try
        {
            var credentials = new ResolvedCloudflareCredentials("account-id", "token", null, null);

            CloudflareCredentialsResolver.PersistAuthFileIfMissing(userProfilePath, credentials);

            var authFilePath = CloudflareCredentialsResolver.GetAuthFilePath(userProfilePath);
            Assert.True(File.Exists(authFilePath));

            var fileContents = File.ReadAllText(authFilePath);
            Assert.Contains("\"account_id\":\"account-id\"", fileContents);
            Assert.Contains("\"api_token\":\"token\"", fileContents);
        }
        finally
        {
            Directory.Delete(userProfilePath, recursive: true);
        }
    }

    [Fact]
    public void ApplyTo_UsesBearerToken_WhenTokenIsPresent()
    {
        var credentials = new ResolvedCloudflareCredentials("account-id", "token", "mail@example.com", "key");
        var options = new CloudflareOptions();

        credentials.ApplyTo(options);

        Assert.Equal("account-id", options.AccountId);
        Assert.IsType<TokenAuthCloudflareHandler>(options.AuthHandler);
    }

    private static string CreateTemporaryDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }
}
