namespace AiLanguageServices.Web.Models;

public class PiiResult
{
    public string RedactedText { get; set; } = string.Empty;
    public List<PiiEntity> Entities { get; set; } = [];
}

public class PiiEntity
{
    public string Text { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public double ConfidenceScore { get; set; }
    public int Offset { get; set; }
    public int Length { get; set; }
}
