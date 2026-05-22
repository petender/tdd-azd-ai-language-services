using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AiLanguageServices.Web.Models;
using AiLanguageServices.Web.Services;

namespace AiLanguageServices.Web.Pages.Management;

public class DashboardModel : PageModel
{
    private readonly TextAnalyticsService? _textAnalytics;
    private readonly CosmosDataService? _dataService;

    public DashboardModel(TextAnalyticsService? textAnalytics = null, CosmosDataService? dataService = null)
    {
        _textAnalytics = textAnalytics;
        _dataService = dataService;
    }

    public List<Review> Reviews { get; set; } = [];
    public int TotalReviews => Reviews.Count;
    public int TotalBookings { get; set; }
    public double AverageRating => Reviews.Count > 0 ? Reviews.Average(r => r.Rating) : 0;
    public int Languages => Reviews.Select(r => r.Language).Distinct().Count();
    public List<string> SummarySentences { get; set; } = [];
    public List<string> TopKeyPhrases { get; set; } = [];

    public async Task OnGetAsync()
    {
        await LoadData();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadData();

        if (_textAnalytics is null) return Page();

        // Combine English reviews for summarization
        var englishTexts = Reviews
            .Where(r => r.Language == "en")
            .Select(r => r.Text)
            .ToList();

        if (englishTexts.Count > 0)
        {
            var combined = string.Join(" ", englishTexts);

            // Extractive summary
            SummarySentences = await _textAnalytics.ExtractSummaryAsync(combined);

            // Key phrases from all English reviews
            TopKeyPhrases = await _textAnalytics.ExtractKeyPhrasesAsync(combined);
            TopKeyPhrases = TopKeyPhrases.Take(20).ToList();
        }

        return Page();
    }

    private async Task LoadData()
    {
        if (_dataService is not null)
        {
            Reviews = await _dataService.GetReviewsAsync();
            var bookings = await _dataService.GetBookingsAsync();
            TotalBookings = bookings.Count;
        }
    }
}
