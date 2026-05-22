namespace AiLanguageServices.Web.Models;

public class SentimentResult
{
    public string Sentiment { get; set; } = string.Empty;
    public double PositiveScore { get; set; }
    public double NeutralScore { get; set; }
    public double NegativeScore { get; set; }
    public List<SentenceSentiment> Sentences { get; set; } = [];
}

public class SentenceSentiment
{
    public string Text { get; set; } = string.Empty;
    public string Sentiment { get; set; } = string.Empty;
    public double PositiveScore { get; set; }
    public double NeutralScore { get; set; }
    public double NegativeScore { get; set; }
}
