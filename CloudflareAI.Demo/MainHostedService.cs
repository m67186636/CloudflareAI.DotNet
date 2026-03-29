using CloudflareAI.Models;
using CloudflareAI.Serivces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

internal class MainHostedService (ILogger<MainHostedService> logger,IServiceProvider serviceProvider,IHostApplicationLifetime applicationLifetime ): BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("MainHostedService is starting.");
        var cloudflareModels=await serviceProvider.GetRequiredService<IModelService>().SearchAsync(new(),stoppingToken);
        var a=cloudflareModels.OfType<CloudflareTextGenerationModel>().Where(x=>x.FunctionCalling).Where(x => x.ContextWindow > 100000).ToArray();
        var model = a.First();


        var textGenerationResults = serviceProvider.GetRequiredService<IRunService>().TextGenerationAsync(model.Name, new() { 
            Stream=true,
            Messages= [
                new("system", "你是一个全能助手"), 
                new("user", "简单表述一下你身份")
                ] }, stoppingToken);

        var t = string.Empty;
        await foreach (var textGenerationResult in textGenerationResults)
        {
            foreach (var choice in textGenerationResult.Choices ?? [])
            {
                if (choice.Delta.HasValue)
                {
                    var reasoningContent = choice.Delta.Value.ReasoningContent;
                    var content = choice.Delta.Value.Content;


                    if (!string.IsNullOrWhiteSpace(content) && t.Equals(nameof(reasoningContent)))
                    {
                        Console.WriteLine();
                        Console.Write(t= nameof(content));
                        Console.WriteLine(":");
                        Console.WriteLine();
                    }
                    if (!string.IsNullOrWhiteSpace(reasoningContent) && t.Equals(nameof(content)))
                    {
                        Console.WriteLine();
                        Console.Write(t = nameof(reasoningContent));
                        Console.WriteLine(":");
                        Console.WriteLine();
                    }
                    Console.Write(reasoningContent??content);
                    if (!string.IsNullOrWhiteSpace(choice.FinishReason))
                    {
                        Console.WriteLine();
                        Console.WriteLine($"usage\tprompt_tokens:{textGenerationResult.Usage.PromptTokens}\tcompletion_tokens:{textGenerationResult.Usage.CompletionTokens}\ttotal_tokens:{textGenerationResult.Usage.TotalTokens}");
                    }
                }
            }
        }

        applicationLifetime.StopApplication();
    }
}