using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CloudflareAI.Models;


public record  struct ModelSearchRequeset(
    [property:JsonPropertyName("author")]string? Author,
    [property: JsonPropertyName("hide_experimental")] bool? HideExperimental,
    [property: JsonPropertyName("page")] int? Page,
    [property: JsonPropertyName("per_page")] int? PerPage,
    [property: JsonPropertyName("search")] string? Search,
    [property: JsonPropertyName("source")] int? Source,
    [property: JsonPropertyName("task")] int? Task
    );


public record struct CloudflareModelDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("source")] int Source,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("task")] CloudflareTaskDto Task,
    [property: JsonPropertyName("created_at"), JsonConverter(typeof(CloudflareDateTimeConverter))] DateTime CreatedAt,
    [property: JsonPropertyName("tags")] List<string> Tags,
    [property: JsonPropertyName("properties")] List<CloudflarePropertyDto> Properties);
public record struct CloudflareTaskDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("description")] string? Description);
public record struct CloudflareTagDto();
public record struct CloudflarePropertyDto(
    [property: JsonPropertyName("property_id")] string PropertyId,
    [property: JsonPropertyName("value")] object Value // 因为 value 既有 string 也有 array，用 object 或 JsonElement);
    );
public record struct CloudflarePriceDto(
    [property: JsonPropertyName("unit")] string Unit,
    [property: JsonPropertyName("price")] decimal Price,
    [property: JsonPropertyName("currency")] string Currency
    );


public enum ModelType
{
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




public abstract class CloudflareModel
{
    [JsonPropertyName("id")]
    public Guid Id { set; get; }
    [JsonPropertyName("source")]
    public int Source { set; get; }
    [JsonPropertyName("name")]
    public string Name { set; get; } = null!;
    [JsonPropertyName("description")]
    public string? Description { set; get; }
    [JsonPropertyName("type")]
    public ModelType Type { set; get; }
    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { set; get; }
    [JsonPropertyName("tags")]
    public List<string> Tags { set; get; } = [];
    [JsonPropertyName("price")]
    public List<CloudflarePriceDto> Price { set; get; } = [];
    [JsonPropertyName("info")]
    public string? Info { set; get; }
    [JsonPropertyName("terms")]
    public string? Terms { set; get; }
}

public class CloudflareDumbPipeModel : CloudflareModel
{
    [JsonPropertyName("async_queue")]
    public bool? AsyncQueue { set; get; }
    [JsonPropertyName("realtime")]
    public bool Realtime { set; get; }
}
public class CloudflareTextGenerationModel : CloudflareModel
{
    [JsonPropertyName("context_window")]
    public int ContextWindow { set; get; }
    [JsonPropertyName("function_calling")]
    public bool FunctionCalling { set; get; }
    [JsonPropertyName("reasoning")]
    public bool Reasoning { set; get; }
    [JsonPropertyName("beta")]
    public bool? Beta { set; get; }
    [JsonPropertyName("planned_deprecation_date")]
    public string? PlannedDeprecationDate { set; get; }
    [JsonPropertyName("lora")]
    public bool? Lora { set; get; }
    [JsonPropertyName("max_batch_prefill_tokens")]
    public int? MaxBatchPrefillTokens { set; get; }
    [JsonPropertyName("max_input_length")]
    public int? MaxInputLength { set; get; }
    [JsonPropertyName("max_total_tokens")]
    public int? MaxTotalTokens { set; get; }
    [JsonPropertyName("async_queue")]
    public bool? AsyncQueue { set; get; }
    [JsonPropertyName("vision")]
    public bool? Vision { set; get; }
}
public class CloudflareTextEmbeddingsModel : CloudflareModel
{
    [JsonPropertyName("context_window")]
    public int ContextWindow { set; get; }
    [JsonPropertyName("async_queue")]
    public bool? AsyncQueue { set; get; }
    [JsonPropertyName("max_input_tokens")]
    public int? MaxTotalTokens { set; get; }
    [JsonPropertyName("output_dimensions")]
    public int? OutputDimensions { set; get; }
}
public class CloudflareTextClassificationModel : CloudflareModel
{
}
public class CloudflareTextToImageModel : CloudflareModel
{
    [JsonPropertyName("partner")]
    public bool? Partner { set; get; }
    [JsonPropertyName("beta")]
    public bool? Beta { set; get; }
}
public class CloudflareTextToSpeechModel : CloudflareModel
{
    [JsonPropertyName("partner")]
    public bool? Partner { set; get; }
    [JsonPropertyName("realtime")]
    public bool? Realtime { set; get; }
    [JsonPropertyName("async_queue")]
    public bool? AsyncQueue { set; get; }
}

public class CloudflareAutomaticSpeechRecognitionModel : CloudflareModel
{
    [JsonPropertyName("partner")]
    public bool? Partner { set; get; }
    [JsonPropertyName("realtime")]
    public bool? Realtime { set; get; }
    [JsonPropertyName("async_queue")]
    public bool? AsyncQueue { set; get; }
    [JsonPropertyName("beta")]
    public bool? Beta { set; get; }
}
public class CloudflareImageToTextModel : CloudflareModel
{
    [JsonPropertyName("beta")]
    public bool? Beta { set; get; }
}
public class CloudflareImageClassificationModel : CloudflareModel
{
}
public class CloudflareTranslationModel : CloudflareModel
{
    [JsonPropertyName("async_queue")]
    public bool? AsyncQueue { set; get; }
    [JsonPropertyName("languages")]
    public string? Languages { set; get; }
}
public class CloudflareSummarizationModel : CloudflareModel
{
    [JsonPropertyName("beta")]
    public bool? Beta { set; get; }
}