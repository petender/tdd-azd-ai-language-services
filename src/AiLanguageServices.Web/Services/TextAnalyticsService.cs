using Azure;
using Azure.AI.TextAnalytics;
using AiLanguageServices.Web.Models;

namespace AiLanguageServices.Web.Services;

public class TextAnalyticsService
{
    private readonly TextAnalyticsClient _client;

    public TextAnalyticsService(TextAnalyticsClient client)
    {
        _client = client;
    }

    public async Task<DetectedLanguage> DetectLanguageAsync(string text)
    {
        var response = await _client.DetectLanguageAsync(text);
        return response.Value;
    }

    public async Task<SentimentResult> AnalyzeSentimentAsync(string text, string? language = null)
    {
        var response = await _client.AnalyzeSentimentAsync(text, language);
        var sentiment = response.Value;

        return new SentimentResult
        {
            Sentiment = sentiment.Sentiment.ToString(),
            PositiveScore = sentiment.ConfidenceScores.Positive,
            NeutralScore = sentiment.ConfidenceScores.Neutral,
            NegativeScore = sentiment.ConfidenceScores.Negative,
            Sentences = sentiment.Sentences.Select(s => new Models.SentenceSentiment
            {
                Text = s.Text,
                Sentiment = s.Sentiment.ToString(),
                PositiveScore = s.ConfidenceScores.Positive,
                NeutralScore = s.ConfidenceScores.Neutral,
                NegativeScore = s.ConfidenceScores.Negative
            }).ToList()
        };
    }

    public async Task<List<EntityResult>> RecognizeEntitiesAsync(string text, string? language = null)
    {
        var response = await _client.RecognizeEntitiesAsync(text, language);
        return response.Value.Select(e => new EntityResult
        {
            Text = e.Text,
            Category = e.Category.ToString(),
            SubCategory = e.SubCategory ?? string.Empty,
            ConfidenceScore = e.ConfidenceScore
        }).ToList();
    }

    public async Task<List<string>> ExtractKeyPhrasesAsync(string text, string? language = null)
    {
        var response = await _client.ExtractKeyPhrasesAsync(text, language);
        return response.Value.ToList();
    }

    public async Task<PiiResult> RecognizePiiAsync(string text, string? language = null)
    {
        var response = await _client.RecognizePiiEntitiesAsync(text, language);
        var pii = response.Value;

        return new PiiResult
        {
            RedactedText = pii.RedactedText,
            Entities = pii.Select(e => new Models.PiiEntity
            {
                Text = e.Text,
                Category = e.Category.ToString(),
                ConfidenceScore = e.ConfidenceScore,
                Offset = e.Offset,
                Length = e.Length
            }).ToList()
        };
    }

    public async Task<List<string>> ExtractSummaryAsync(string text, string? language = null)
    {
        var actions = new TextAnalyticsActions
        {
            ExtractiveSummarizeActions = [new ExtractiveSummarizeAction { MaxSentenceCount = 3 }]
        };

        var operation = await _client.StartAnalyzeActionsAsync([text], actions, language);
        await operation.WaitForCompletionAsync();

        var sentences = new List<string>();
        await foreach (var page in operation.Value)
        {
            foreach (var result in page.ExtractiveSummarizeResults)
            {
                foreach (var doc in result.DocumentsResults)
                {
                    sentences.AddRange(doc.Sentences.Select(s => s.Text));
                }
            }
        }
        return sentences;
    }
}
