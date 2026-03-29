using Cloudflare.Ai;
using CloudflareAI.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http.Json;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CloudflareAI.Serivces;
public interface IModelService
{
    ValueTask<IReadOnlyCollection<CloudflareModel>> SearchAsync(ModelSearchRequeset request, CancellationToken cancellationToken);
}
internal class ModelService : CloudflareApiServiceBase, IModelService
{
    public ModelService(IServiceProvider serviceProvider) : base(serviceProvider)
    {
    }

    public async ValueTask<IReadOnlyCollection<CloudflareModel>> SearchAsync(ModelSearchRequeset request, CancellationToken cancellationToken)
    {
        if (!request.PerPage.HasValue) request.PerPage = 1000;
        var cloudflareModelDtos= (await GetAsync<List<CloudflareModelDto>>("/ai/models/search", cancellationToken, request).ConfigureAwait(false));
        return cloudflareModelDtos.Select(MapFromDto).ToList().AsReadOnly();
    }

    private CloudflareModel MapFromDto(CloudflareModelDto dto)
    {
        var type = GetType(dto.Task.Name);
        CloudflareModel cloudflareModel=type switch
        {
            ModelType.DumbPipe => new CloudflareDumbPipeModel(),
            ModelType.TextGeneration => new CloudflareTextGenerationModel(),
            ModelType.TextEmbeddings => new CloudflareTextEmbeddingsModel(),
            ModelType.TextClassification => new CloudflareTextClassificationModel(),
            ModelType.TextToImage => new CloudflareTextToImageModel(),
            ModelType.TextToSpeech => new CloudflareTextToSpeechModel(),
            ModelType.AutomaticSpeechRecognition => new CloudflareAutomaticSpeechRecognitionModel(),
            ModelType.ImageToText => new CloudflareImageToTextModel(),
            ModelType.ImageClassification => new CloudflareImageClassificationModel(),
            ModelType.Translation => new CloudflareTranslationModel(),
            ModelType.Summarization => new CloudflareSummarizationModel(),
            _ => throw new Exception()
        };
        cloudflareModel.Id = dto.Id;
        cloudflareModel.Name = dto.Name;
        cloudflareModel.Description= dto.Description;
        cloudflareModel.CreatedAt = dto.CreatedAt;
        cloudflareModel.Source = dto.Source;
        cloudflareModel.Type = type;
        cloudflareModel.Tags = dto.Tags;
        BindProperties(cloudflareModel, dto.Properties);
        return cloudflareModel;
    }

    private void BindProperties(object modelData, List<CloudflarePropertyDto> properties)
    {
        var map=modelData.GetType().GetProperties().Where(x=>x.CanWrite).ToDictionary(GetPropertryName);
        foreach (var p in properties)
        {
            if (map.TryGetValue(p.PropertyId, out var property))
            {
                var value = p.Value;
                if (value is JsonElement element)
                {
                    if (property.PropertyType == typeof(string))
                    {
                        value = element.ToString();
                    }
                    else
                    {
                        try
                        {

                            value = JsonSerializer.Deserialize(element.ToString(), property.PropertyType);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine();
                        }
                    }
                }
                property.SetValue(modelData, value);
            }
            else {
                throw new Exception();
            }
        }
    }

    private string GetPropertryName(PropertyInfo propertyInfo)
    {
        return propertyInfo.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? propertyInfo.Name;
    }

    private ModelType GetType(string name) => name switch
    {
        "Dumb Pipe" => ModelType.DumbPipe,
        "Text Generation" => ModelType.TextGeneration,
        "Text Embeddings" => ModelType.TextEmbeddings,
        "Text Classification" => ModelType.TextClassification,
        "Text-to-Image" => ModelType.TextToImage,
        "Text-to-Speech" => ModelType.TextToSpeech,
        "Automatic Speech Recognition" => ModelType.AutomaticSpeechRecognition,
        "Image-to-Text" => ModelType.ImageToText,
        "Image Classification" => ModelType.ImageClassification,
        "Translation" => ModelType.Translation,
        "Summarization" => ModelType.Summarization,
        _ =>throw new Exception()
    };
        

}
