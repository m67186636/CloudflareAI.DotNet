using CloudflareAI.Options;

namespace CloudflareAI.Tests;

public sealed class CloudflareOptionsTests
{
    [Fact]
    public void Validate_NullAccountId_ThrowsArgumentException()
    {
        // 准备
        var options = new CloudflareOptions { AccountId = null! };
        options.UseTokenAuth("test-token");

        // 执行并断言
        Assert.Throws<ArgumentNullException>(() => options.Validate());
    }

    [Fact]
    public void Validate_EmptyAccountId_ThrowsArgumentException()
    {
        // 准备
        var options = new CloudflareOptions { AccountId = string.Empty };
        options.UseTokenAuth("test-token");

        // 执行并断言
        Assert.Throws<ArgumentException>(() => options.Validate());
    }

    [Fact]
    public void Validate_WhitespaceAccountId_ThrowsArgumentException()
    {
        // 准备
        var options = new CloudflareOptions { AccountId = "   " };
        options.UseTokenAuth("test-token");

        // 执行并断言
        Assert.Throws<ArgumentException>(() => options.Validate());
    }

    [Fact]
    public void Validate_NullBaseUrl_ThrowsArgumentException()
    {
        // 准备
        var options = new CloudflareOptions
        {
            AccountId = "test-account-id",
            BaseUrl = null!
        };
        options.UseTokenAuth("test-token");

        // 执行并断言
        Assert.Throws<ArgumentNullException>(() => options.Validate());
    }

    [Fact]
    public void Validate_EmptyBaseUrl_ThrowsArgumentException()
    {
        // 准备
        var options = new CloudflareOptions
        {
            AccountId = "test-account-id",
            BaseUrl = string.Empty
        };
        options.UseTokenAuth("test-token");

        // 执行并断言
        Assert.Throws<ArgumentException>(() => options.Validate());
    }

    [Fact]
    public void Validate_NoAuthHandler_ThrowsInvalidOperationException()
    {
        // 准备
        var options = new CloudflareOptions { AccountId = "test-account-id" };

        // 执行并断言
        Assert.Throws<InvalidOperationException>(() => options.Validate());
    }

    [Fact]
    public void Validate_ValidTokenAuth_DoesNotThrow()
    {
        // 准备
        var options = new CloudflareOptions { AccountId = "test-account-id" };
        options.UseTokenAuth("test-token");

        // 执行并断言
        var exception = Record.Exception(() => options.Validate());
        Assert.Null(exception);
    }

    [Fact]
    public void Validate_ValidEmailAuth_DoesNotThrow()
    {
        // 准备
        var options = new CloudflareOptions { AccountId = "test-account-id" };
        options.UseEmailAuth("test@example.com", "test-key");

        // 执行并断言
        var exception = Record.Exception(() => options.Validate());
        Assert.Null(exception);
    }
}
