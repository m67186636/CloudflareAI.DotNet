using CloudflareAI.Models;
using CloudflareAI.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

internal sealed class MainHostedService : BackgroundService
{
    private readonly ILogger<MainHostedService> _logger;
    private readonly IModelService _modelService;
    private readonly IRunService _runService;
    private readonly IHostApplicationLifetime _applicationLifetime;

    public MainHostedService(
        ILogger<MainHostedService> logger,
        IModelService modelService,
        IRunService runService,
        IHostApplicationLifetime applicationLifetime)
    {
        _logger = logger;
        _modelService = modelService;
        _runService = runService;
        _applicationLifetime = applicationLifetime;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            _logger.LogInformation("Loading available Cloudflare text-generation models.");

            var requestedModel = Environment.GetEnvironmentVariable("CLOUDFLARE_MODEL");
            var models = await _modelService.SearchAsync(new ModelSearchRequest(), stoppingToken);

            var selectedModel = models
                .OfType<CloudflareTextGenerationModel>()
                .Where(model => requestedModel is null || string.Equals(model.Name, requestedModel, StringComparison.OrdinalIgnoreCase))
                .Where(model => model.FunctionCalling)
                .FirstOrDefault();

            if (selectedModel is null)
            {
                _logger.LogError("No matching text-generation model was found. Set CLOUDFLARE_MODEL to a valid model name.");
                return;
            }

            _logger.LogInformation("Using model {ModelName}.", selectedModel.Name);

            var request = new CloudflareTextGenerationRequest(
                Messages:
                [
                    new CloudflareMessage("system", "你是一个全能助手"),
                    new CloudflareMessage("user", "简单表述一下你身份")
                ],
                FrequencyPenalty: null,
                Functions: null,
                MaxTokens: null,
                PresencePenalty: null,
                Raw: null,
                RepetitionPenalty: null,
                ResponseFormat: null,
                Seed: null,
                Stream: true,
                Temperature: null,
                Tools: null,
                TopK: null,
                TopP: null);

            await foreach (var result in _runService.TextGenerationAsync(selectedModel.Name, request, stoppingToken))
            {
                foreach (var choice in result.Choices ?? [])
                {
                    if (choice.Delta is { } delta)
                    {
                        var text = delta.ReasoningContent ?? delta.Content;
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            Console.Write(text);
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(choice.FinishReason) && result.Usage is { } usage)
                    {
                        Console.WriteLine();
                        Console.WriteLine(
                            $"usage\tprompt_tokens:{usage.PromptTokens}\tcompletion_tokens:{usage.CompletionTokens}\ttotal_tokens:{usage.TotalTokens}");
                    }
                }
            }
        }
        catch (Exception e) {
            Console.WriteLine(  );
        }
        finally
        {
            _applicationLifetime.StopApplication();
        }
    }
}
