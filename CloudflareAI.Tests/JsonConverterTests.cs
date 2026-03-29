using CloudflareAI.Models;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

namespace CloudflareAI.Tests;

public sealed class JsonConverterTests
{
    [Fact]
    public void CloudflareDateTimeConverter_CloudflareFormat_ReturnsCorrectDateTime()
    {
        var json = """{"created": "2021-01-01 00:00:00.000"}""";
        var options = new JsonSerializerOptions();
        options.Converters.Add(new CloudflareDateTimeConverter());

        var result = JsonSerializer.Deserialize<TestDto>(json, options);

        Assert.NotNull(result);
        Assert.Equal(new DateTime(2021, 1, 1, 0, 0, 0, DateTimeKind.Utc), result.Created);
    }

    [Fact]
    public void CloudflareDateTimeConverter_Iso8601Format_ReturnsCorrectDateTime()
    {
        var json = """{"created": "2021-01-01T12:30:45Z"}""";
        var options = new JsonSerializerOptions();
        options.Converters.Add(new CloudflareDateTimeConverter());

        var result = JsonSerializer.Deserialize<TestDto>(json, options);

        Assert.NotNull(result);
        Assert.Equal(new DateTime(2021, 1, 1, 12, 30, 45, DateTimeKind.Utc), result.Created);
    }

    [Fact]
    public void CloudflareDateTimeConverter_CloudflareFormatWithMilliseconds_ReturnsCorrectDateTime()
    {
        var json = """{"created": "2021-01-01 00:00:00.123"}""";
        var options = new JsonSerializerOptions();
        options.Converters.Add(new CloudflareDateTimeConverter());

        var result = JsonSerializer.Deserialize<TestDto>(json, options);

        Assert.NotNull(result);
        Assert.Equal(new DateTime(2021, 1, 1, 0, 0, 0, 123, DateTimeKind.Utc), result.Created);
    }

    [Fact]
    public void CloudflareDateTimeConverter_EmptyString_ThrowsJsonException()
    {
        var json = """{"created": ""}""";
        var options = new JsonSerializerOptions();
        options.Converters.Add(new CloudflareDateTimeConverter());

        var exception = Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<TestDto>(json, options));

        Assert.Contains("Cloudflare date value is missing", exception.Message);
    }

    [Fact]
    public void CloudflareDateTimeConverter_WhitespaceString_ThrowsJsonException()
    {
        var json = """{"created": "   "}""";
        var options = new JsonSerializerOptions();
        options.Converters.Add(new CloudflareDateTimeConverter());

        var exception = Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<TestDto>(json, options));

        Assert.Contains("Cloudflare date value is missing", exception.Message);
    }

    [Fact]
    public void CloudflareDateTimeConverter_InvalidFormat_ThrowsFormatException()
    {
        var json = """{"created": "not-a-date"}""";
        var options = new JsonSerializerOptions();
        options.Converters.Add(new CloudflareDateTimeConverter());

        Assert.Throws<FormatException>(() =>
            JsonSerializer.Deserialize<TestDto>(json, options));
    }

    [Fact]
    public void CloudflareDateTimeConverter_Write_OutputsCloudflareFormat()
    {
        var dto = new TestDto { Created = new DateTime(2021, 1, 1, 12, 30, 45, 123, DateTimeKind.Utc) };
        var options = new JsonSerializerOptions();
        options.Converters.Add(new CloudflareDateTimeConverter());

        var json = JsonSerializer.Serialize(dto, options);

        Assert.Contains("2021-01-01 12:30:45.123", json);
    }

    [Fact]
    public void CloudflareDateTimeConverter_RoundTrip_PreservesValue()
    {
        var original = new TestDto { Created = new DateTime(2021, 6, 15, 14, 22, 33, 456, DateTimeKind.Utc) };
        var options = new JsonSerializerOptions();
        options.Converters.Add(new CloudflareDateTimeConverter());

        var json = JsonSerializer.Serialize(original, options);
        var deserialized = JsonSerializer.Deserialize<TestDto>(json, options);

        Assert.NotNull(deserialized);
        Assert.Equal(original.Created, deserialized.Created);
    }

    private sealed class TestDto
    {
        [JsonPropertyName("created")]
        [JsonConverter(typeof(CloudflareDateTimeConverter))]
        public DateTime Created { get; set; }
    }
}
