namespace AiLanguageServices.Web.Models;

public class EntityResult
{
    public string Text { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string SubCategory { get; set; } = string.Empty;
    public double ConfidenceScore { get; set; }
}
