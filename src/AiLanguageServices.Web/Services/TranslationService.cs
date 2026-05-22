using Azure;
using Azure.AI.Translation.Text;

namespace AiLanguageServices.Web.Services;

public class TranslationService
{
    private readonly TextTranslationClient _client;

    public TranslationService(TextTranslationClient client)
    {
        _client = client;
    }

    public async Task<TranslationResult> TranslateAsync(string text, string targetLanguage, string? sourceLanguage = null)
    {
        var content = new[] { text };

        var response = await _client.TranslateAsync(targetLanguage, content, sourceLanguage: sourceLanguage);
        var translation = response.Value.FirstOrDefault();

        if (translation is null)
            return new TranslationResult { OriginalText = text, TranslatedText = text };

        var detectedLang = translation.DetectedLanguage;
        var translated = translation.Translations.FirstOrDefault();

        return new TranslationResult
        {
            OriginalText = text,
            TranslatedText = translated?.Text ?? text,
            DetectedSourceLanguage = detectedLang?.Language ?? sourceLanguage ?? "unknown",
            TargetLanguage = targetLanguage
        };
    }

    public static Dictionary<string, string> GetSupportedLanguages() => new()
    {
        ["en"] = "English",
        ["es"] = "Spanish",
        ["fr"] = "French",
        ["de"] = "German",
        ["ja"] = "Japanese",
        ["it"] = "Italian",
        ["pt"] = "Portuguese",
        ["zh-Hans"] = "Chinese (Simplified)",
        ["ar"] = "Arabic",
        ["ko"] = "Korean"
    };
}

public class TranslationResult
{
    public string OriginalText { get; set; } = string.Empty;
    public string TranslatedText { get; set; } = string.Empty;
    public string DetectedSourceLanguage { get; set; } = string.Empty;
    public string TargetLanguage { get; set; } = string.Empty;
}
