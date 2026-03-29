using System.Text.Json;
using System.Text.Json.Serialization;

namespace CloudflareAI.Models;

/// <summary>
/// 表示 Cloudflare 模型搜索端点支持的查询参数。
/// </summary>
public record struct ModelSearchRequest(
    [property: JsonPropertyName("author")] string? Author,
    [property: JsonPropertyName("hide_experimental")] bool? HideExperimental,
    [property: JsonPropertyName("page")] int? Page,
    [property: JsonPropertyName("per_page")] int? PerPage,
    [property: JsonPropertyName("search")] string? Search,
    [property: JsonPropertyName("source")] int? Source,
    [property: JsonPropertyName("task")] int? Task);

/// <summary>
/// 原拼写错误的请求类型的兼容别名。
/// </summary>
[Obsolete("Use ModelSearchRequest instead. This type will be removed in a future version.")]
public record struct ModelSearchRequeset(
    [property: JsonPropertyName("author")] string? Author,
    [property: JsonPropertyName("hide_experimental")] bool? HideExperimental,
    [property: JsonPropertyName("page")] int? Page,
    [property: JsonPropertyName("per_page")] int? PerPage,
    [property: JsonPropertyName("search")] string? Search,
    [property: JsonPropertyName("source")] int? Source,
    [property: JsonPropertyName("task")] int? Task)
{
    public static implicit operator ModelSearchRequest(ModelSearchRequeset request)
    {
        return new ModelSearchRequest(
            request.Author,
            request.HideExperimental,
            request.Page,
            request.PerPage,
            request.Search,
            request.Source,
            request.Task);
    }
}

internal sealed record class CloudflareModelDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("source")] int Source,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("task")] CloudflareTaskDto Task,
    [property: JsonPropertyName("created_at"), JsonConverter(typeof(CloudflareDateTimeConverter))] DateTime CreatedAt,
    [property: JsonPropertyName("tags")] IReadOnlyCollection<string> Tags,
    [property: JsonPropertyName("properties")] IReadOnlyCollection<CloudflarePropertyDto> Properties);

internal sealed record class CloudflareTaskDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("description")] string? Description);

internal sealed record class CloudflarePropertyDto(
    [property: JsonPropertyName("property_id")] string PropertyId,
    [property: JsonPropertyName("value")] JsonElement Value);

/// <summary>
/// 表示 Cloudflare 发布的定价条目。
/// </summary>
public record struct CloudflarePriceDto(
    [property: JsonPropertyName("unit")] string Unit,
    [property: JsonPropertyName("price")] decimal Price,
    [property: JsonPropertyName("currency")] string Currency);

/// <summary>
/// 对支持的 Cloudflare 模型任务进行分类。
/// </summary>
public enum ModelType
{
    Unknown,
    DumbPipe,
    TextGeneration,
    TextEmbeddings,
    TextClassification,
    TextToImage,
    TextToSpeech,
    AutomaticSpeechRecognition,
    ImageToText,
    ImageClassification,
    Translation,
    Summarization
}

/// <summary>
/// Cloudflare 搜索 API 返回的模型元数据的基类型。
/// </summary>
public abstract class CloudflareModel
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("source")]
    public int Source { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("type")]
    public ModelType Type { get; set; }

    [JsonPropertyName("task_name")]
    public string TaskName { get; set; } = string.Empty;

    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("tags")]
    public IReadOnlyCollection<string> Tags { get; set; } = [];

    [JsonPropertyName("price")]
    public IReadOnlyCollection<CloudflarePriceDto> Price { get; set; } = [];

    [JsonPropertyName("info")]
    public string? Info { get; set; }

    [JsonPropertyName("terms")]
    public string? Terms { get; set; }

    [JsonIgnore]
    public IDictionary<string, JsonElement> AdditionalProperties { get; } = new Dictionary<string, JsonElement>(StringComparer.OrdinalIgnoreCase);
}

/// <summary>
/// 透传管道模型的元数据。
/// </summary>
public class CloudflareDumbPipeModel : CloudflareModel
{
    [JsonPropertyName("async_queue")]
    public bool? AsyncQueue { get; set; }

    [JsonPropertyName("realtime")]
    public bool Realtime { get; set; }
}

/// <summary>
/// 文本生成模型的元数据。
/// </summary>
public class CloudflareTextGenerationModel : CloudflareModel
{
    [JsonPropertyName("context_window")]
    public int ContextWindow { get; set; }

    [JsonPropertyName("function_calling")]
    public bool FunctionCalling { get; set; }

    [JsonPropertyName("reasoning")]
    public bool Reasoning { get; set; }

    [JsonPropertyName("beta")]
    public bool? Beta { get; set; }

    [JsonPropertyName("planned_deprecation_date")]
    public string? PlannedDeprecationDate { get; set; }

    [JsonPropertyName("lora")]
    public bool? Lora { get; set; }

    [JsonPropertyName("max_batch_prefill_tokens")]
    public int? MaxBatchPrefillTokens { get; set; }

    [JsonPropertyName("max_input_length")]
    public int? MaxInputLength { get; set; }

    [JsonPropertyName("max_total_tokens")]
    public int? MaxTotalTokens { get; set; }

    [JsonPropertyName("async_queue")]
    public bool? AsyncQueue { get; set; }

    [JsonPropertyName("vision")]
    public bool? Vision { get; set; }
}

/// <summary>
/// 嵌入模型的元数据。
/// </summary>
public class CloudflareTextEmbeddingsModel : CloudflareModel
{
    [JsonPropertyName("context_window")]
    public int ContextWindow { get; set; }

    [JsonPropertyName("async_queue")]
    public bool? AsyncQueue { get; set; }

    [JsonPropertyName("max_input_tokens")]
    public int? MaxInputTokens { get; set; }

    [JsonPropertyName("output_dimensions")]
    public int? OutputDimensions { get; set; }
}

/// <summary>
/// 文本分类模型的元数据。
/// </summary>
public class CloudflareTextClassificationModel : CloudflareModel;

/// <summary>
/// 文本到图像模型的元数据。
/// </summary>
public class CloudflareTextToImageModel : CloudflareModel
{
    [JsonPropertyName("partner")]
    public bool? Partner { get; set; }

    [JsonPropertyName("beta")]
    public bool? Beta { get; set; }
}

/// <summary>
/// 文本到语音模型的元数据。
/// </summary>
public class CloudflareTextToSpeechModel : CloudflareModel
{
    [JsonPropertyName("partner")]
    public bool? Partner { get; set; }

    [JsonPropertyName("realtime")]
    public bool? Realtime { get; set; }

    [JsonPropertyName("async_queue")]
    public bool? AsyncQueue { get; set; }
}

/// <summary>
/// 自动语音识别模型的元数据。
/// </summary>
public class CloudflareAutomaticSpeechRecognitionModel : CloudflareModel
{
    [JsonPropertyName("partner")]
    public bool? Partner { get; set; }

    [JsonPropertyName("realtime")]
    public bool? Realtime { get; set; }

    [JsonPropertyName("async_queue")]
    public bool? AsyncQueue { get; set; }

    [JsonPropertyName("beta")]
    public bool? Beta { get; set; }
}

/// <summary>
/// 图像到文本模型的元数据。
/// </summary>
public class CloudflareImageToTextModel : CloudflareModel
{
    [JsonPropertyName("beta")]
    public bool? Beta { get; set; }
}

/// <summary>
/// 图像分类模型的元数据。
/// </summary>
public class CloudflareImageClassificationModel : CloudflareModel;

/// <summary>
/// 翻译模型的元数据。
/// </summary>
public class CloudflareTranslationModel : CloudflareModel
{
    [JsonPropertyName("async_queue")]
    public bool? AsyncQueue { get; set; }

    [JsonPropertyName("languages")]
    public string? Languages { get; set; }
}

/// <summary>
/// 摘要模型的元数据。
/// </summary>
public class CloudflareSummarizationModel : CloudflareModel
{
    [JsonPropertyName("beta")]
    public bool? Beta { get; set; }
}

/// <summary>
/// 当 Cloudflare 引入 SDK 尚不支持的任务类型时使用的回退模型。
/// </summary>
public sealed class CloudflareUnknownModel : CloudflareModel;
