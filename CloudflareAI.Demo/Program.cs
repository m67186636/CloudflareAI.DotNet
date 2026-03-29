using CloudflareAI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder();
builder.Services.AddLogging();
builder.Services.AddCloudflareAI();
builder.Services.AddHostedService<MainHostedService>();
var host = builder.Build();

await host.RunAsync();

