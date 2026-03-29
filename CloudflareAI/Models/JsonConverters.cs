using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CloudflareAI.Models;

/// <summary>
/// 处理 Cloudflare 模型元数据端点返回的日期格式。
/// </summary>
public sealed class CloudflareDateTimeConverter : JsonConverter<DateTime>
{
    private const string CloudflareTimestampFormat = "yyyy-MM-dd HH:mm:ss.fff";

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new JsonException("Cloudflare date value is missing.");
        }

        if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsed))
        {
            return parsed;
        }

        return DateTime.ParseExact(
            value,
            CloudflareTimestampFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(CloudflareTimestampFormat, CultureInfo.InvariantCulture));
    }
}
