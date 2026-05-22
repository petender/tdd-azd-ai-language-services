using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AiLanguageServices.Web.Models;
using AiLanguageServices.Web.Services;

namespace AiLanguageServices.Web.Pages.FrontDesk;

public class LanguageDetectionModel : PageModel
{
    private readonly TextAnalyticsService? _textAnalytics;
    private readonly CosmosDataService? _dataService;

    public LanguageDetectionModel(TextAnalyticsService? textAnalytics = null, CosmosDataService? dataService = null)
    {
        _textAnalytics = textAnalytics;
        _dataService = dataService;
    }

    [BindProperty]
    public string InputText { get; set; } = string.Empty;

    public string? DetectedLanguage { get; set; }
    public string? DetectedIso { get; set; }
    public double Confidence { get; set; }
    public List<Review> SampleReviews { get; set; } = [];

    public async Task OnGetAsync()
    {
        await LoadSamples();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadSamples();

        if (_textAnalytics is null || string.IsNullOrWhiteSpace(InputText))
            return Page();

        var result = await _textAnalytics.DetectLanguageAsync(InputText);
        DetectedLanguage = result.Name;
        DetectedIso = result.Iso6391Name;
        Confidence = result.ConfidenceScore;

        return Page();
    }

    private async Task LoadSamples()
    {
        if (_dataService is not null)
        {
            var all = await _dataService.GetReviewsAsync();
            SampleReviews = all.Take(5).ToList();
        }
    }
}
