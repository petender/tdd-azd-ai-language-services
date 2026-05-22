using Azure;
using Azure.AI.TextAnalytics;
using Azure.AI.Translation.Text;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Azure.Cosmos;
using AiLanguageServices.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddApplicationInsightsTelemetry();

var credential = new DefaultAzureCredential();

// Key Vault — retrieve AI service keys
var keyVaultUri = builder.Configuration["AZURE_KEY_VAULT_URI"];
string? aiLanguageKey = null;
string? aiTranslatorKey = null;

if (!string.IsNullOrEmpty(keyVaultUri))
{
    var secretClient = new SecretClient(new Uri(keyVaultUri), credential);
    aiLanguageKey = (await secretClient.GetSecretAsync("ai-language-key")).Value.Value;
    aiTranslatorKey = (await secretClient.GetSecretAsync("ai-translator-key")).Value.Value;
}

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
if (!string.IsNullOrEmpty(aiLanguageEndpoint) && !string.IsNullOrEmpty(aiLanguageKey))
{
    var textClient = new TextAnalyticsClient(
        new Uri(aiLanguageEndpoint),
        new AzureKeyCredential(aiLanguageKey));
    builder.Services.AddSingleton(textClient);
    builder.Services.AddSingleton<TextAnalyticsService>();
}

// AI Translator
var aiTranslatorEndpoint = builder.Configuration["AI_TRANSLATOR_ENDPOINT"];
if (!string.IsNullOrEmpty(aiTranslatorEndpoint) && !string.IsNullOrEmpty(aiTranslatorKey))
{
    var translatorClient = new TextTranslationClient(
        new AzureKeyCredential(aiTranslatorKey));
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
