using CloudflareAI.Models;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CloudflareAI.Services;

/// <summary>
/// 提供对 Cloudflare 模型元数据的访问能力。
/// </summary>
public interface IModelService
{
    /// <summary>
    /// 使用指定筛选条件搜索可用模型。
    /// </summary>
    ValueTask<IReadOnlyCollection<CloudflareModel>> SearchAsync(ModelSearchRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// 为旧请求类型名称提供的向后兼容重载。
    /// </summary>
    [Obsolete("Use SearchAsync(ModelSearchRequest, CancellationToken) instead. This overload will be removed in a future version.")]
    ValueTask<IReadOnlyCollection<CloudflareModel>> SearchAsync(ModelSearchRequeset request, CancellationToken cancellationToken);
}

internal sealed class ModelService : CloudflareApiServiceBase, IModelService
{
    private const int DefaultPageSize = 1000;

    private static readonly IReadOnlyDictionary<ModelType, Func<CloudflareModel>> ModelFactories =
        new Dictionary<ModelType, Func<CloudflareModel>>
        {
            [ModelType.DumbPipe] = static () => new CloudflareDumbPipeModel(),
            [ModelType.TextGeneration] = static () => new CloudflareTextGenerationModel(),
            [ModelType.TextEmbeddings] = static () => new CloudflareTextEmbeddingsModel(),
            [ModelType.TextClassification] = static () => new CloudflareTextClassificationModel(),
            [ModelType.TextToImage] = static () => new CloudflareTextToImageModel(),
            [ModelType.TextToSpeech] = static () => new CloudflareTextToSpeechModel(),
            [ModelType.AutomaticSpeechRecognition] = static () => new CloudflareAutomaticSpeechRecognitionModel(),
            [ModelType.ImageToText] = static () => new CloudflareImageToTextModel(),
            [ModelType.ImageClassification] = static () => new CloudflareImageClassificationModel(),
            [ModelType.Translation] = static () => new CloudflareTranslationModel(),
            [ModelType.Summarization] = static () => new CloudflareSummarizationModel(),
            [ModelType.Unknown] = static () => new CloudflareUnknownModel()
        };

    private static readonly IReadOnlyDictionary<string, ModelType> TaskTypeMap =
        new Dictionary<string, ModelType>(StringComparer.OrdinalIgnoreCase)
        {
            ["Dumb Pipe"] = ModelType.DumbPipe,
            ["Text Generation"] = ModelType.TextGeneration,
            ["Text Embeddings"] = ModelType.TextEmbeddings,
            ["Text Classification"] = ModelType.TextClassification,
            ["Text-to-Image"] = ModelType.TextToImage,
            ["Text-to-Speech"] = ModelType.TextToSpeech,
            ["Automatic Speech Recognition"] = ModelType.AutomaticSpeechRecognition,
            ["Image-to-Text"] = ModelType.ImageToText,
            ["Image Classification"] = ModelType.ImageClassification,
            ["Translation"] = ModelType.Translation,
            ["Summarization"] = ModelType.Summarization
        };

    public ModelService(CloudflareClient client)
        : base(client)
    {
    }

    [Obsolete("Use SearchAsync(ModelSearchRequest, CancellationToken) instead. This overload will be removed in a future version.")]
    public ValueTask<IReadOnlyCollection<CloudflareModel>> SearchAsync(ModelSearchRequeset request, CancellationToken cancellationToken)
    {
        return SearchAsync((ModelSearchRequest)request, cancellationToken);
    }

    public async ValueTask<IReadOnlyCollection<CloudflareModel>> SearchAsync(ModelSearchRequest request, CancellationToken cancellationToken)
    {
        var actualRequest = request with
        {
            PerPage = request.PerPage ?? DefaultPageSize
        };

        var cloudflareModelDtos = await GetAsync<List<CloudflareModelDto>>("/ai/models/search", cancellationToken, actualRequest)
            .ConfigureAwait(false);

        return cloudflareModelDtos.Select(MapFromDto).ToArray();
    }

    private static CloudflareModel MapFromDto(CloudflareModelDto dto)
    {
        var type = GetModelType(dto.Task.Name);
        var cloudflareModel = ModelFactories[type].Invoke();

        cloudflareModel.Id = dto.Id;
        cloudflareModel.Name = dto.Name;
        cloudflareModel.Description = dto.Description;
        cloudflareModel.CreatedAt = dto.CreatedAt;
        cloudflareModel.Source = dto.Source;
        cloudflareModel.Type = type;
        cloudflareModel.TaskName = dto.Task.Name;
        cloudflareModel.Tags = dto.Tags;

        BindProperties(cloudflareModel, dto.Properties);
        return cloudflareModel;
    }

    private static void BindProperties(CloudflareModel model, IReadOnlyCollection<CloudflarePropertyDto> properties)
    {
        var writableProperties = model
            .GetType()
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.CanWrite)
            .ToDictionary(GetPropertyName, StringComparer.OrdinalIgnoreCase);

        foreach (var propertyDto in properties)
        {
            if (!writableProperties.TryGetValue(propertyDto.PropertyId, out var property))
            {
                model.AdditionalProperties[propertyDto.PropertyId] = propertyDto.Value.Clone();
                continue;
            }

            try
            {
                var deserializedValue = propertyDto.Value.Deserialize(property.PropertyType, SerializerOptions);
                property.SetValue(model, deserializedValue);
            }
            catch (JsonException)
            {
                // JSON 反序列化失败，将原始值存入附加属性
                model.AdditionalProperties[propertyDto.PropertyId] = propertyDto.Value.Clone();
            }
            catch (InvalidCastException)
            {
                // 类型转换失败，将原始值存入附加属性
                model.AdditionalProperties[propertyDto.PropertyId] = propertyDto.Value.Clone();
            }
            catch (ArgumentException)
            {
                // 参数无效，将原始值存入附加属性
                model.AdditionalProperties[propertyDto.PropertyId] = propertyDto.Value.Clone();
            }
        }
    }

    private static string GetPropertyName(PropertyInfo propertyInfo)
    {
        return propertyInfo.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? propertyInfo.Name;
    }

    private static ModelType GetModelType(string taskName)
    {
        return TaskTypeMap.TryGetValue(taskName, out var modelType)
            ? modelType
            : ModelType.Unknown;
    }
}
