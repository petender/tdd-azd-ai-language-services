using Azure;
using Azure.AI.TextAnalytics;
using Azure.AI.Translation.Text;
using Azure.Identity;
using Microsoft.Azure.Cosmos;
using AiLanguageServices.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddApplicationInsightsTelemetry();

var credential = new DefaultAzureCredential();

// Azure AI services — managed identity

// Cosmos DB — managed identity (keyless)
var cosmosEndpoint = builder.Configuration["AZURE_COSMOS_ENDPOINT"];
if (!string.IsNullOrEmpty(cosmosEndpoint))
{
    var cosmosClient = new CosmosClient(cosmosEndpoint, credential, new CosmosClientOptions
    {
        SerializerOptions = new CosmosSerializationOptions
        {
            PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
        }
    });
    builder.Services.AddSingleton(cosmosClient);
    builder.Services.AddSingleton<CosmosDataService>();
}

// AI Language (Text Analytics)
var aiLanguageEndpoint = builder.Configuration["AI_LANGUAGE_ENDPOINT"];
if (!string.IsNullOrEmpty(aiLanguageEndpoint))
{
    var textClient = new TextAnalyticsClient(
        new Uri(aiLanguageEndpoint),
        credential);
    builder.Services.AddSingleton(textClient);
    builder.Services.AddSingleton<TextAnalyticsService>();
}

// AI Translator
var aiTranslatorEndpoint = builder.Configuration["AI_TRANSLATOR_ENDPOINT"];
if (!string.IsNullOrEmpty(aiTranslatorEndpoint))
{
    var translatorClient = new TextTranslationClient(
        credential,
        new TextTranslationClientOptions());
    builder.Services.AddSingleton(translatorClient);
    builder.Services.AddSingleton<TranslationService>();
}

var app = builder.Build();

// Seed Cosmos DB data on startup
if (app.Services.GetService<CosmosDataService>() is { } dataService)
{
    try
    {
        await dataService.SeedDataAsync();
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Failed to seed Cosmos DB data — database may not be provisioned yet");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
