namespace AiLanguageServices.Web.Models;

public class AiResult
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ReviewId { get; set; } = string.Empty;
    public string AnalysisType { get; set; } = string.Empty;
    public string ResultJson { get; set; } = string.Empty;
    public DateTime AnalyzedAt { get; set; } = DateTime.UtcNow;
}
