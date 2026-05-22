using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AiLanguageServices.Web.Models;
using AiLanguageServices.Web.Services;

namespace AiLanguageServices.Web.Pages.BackOffice;

public class SentimentModel : PageModel
{
    private readonly TextAnalyticsService? _textAnalytics;
    private readonly CosmosDataService? _dataService;

    public SentimentModel(TextAnalyticsService? textAnalytics = null, CosmosDataService? dataService = null)
    {
        _textAnalytics = textAnalytics;
        _dataService = dataService;
    }

    [BindProperty]
    public string InputText { get; set; } = string.Empty;

    public SentimentResult? Result { get; set; }
    public List<Review> Reviews { get; set; } = [];

    public async Task OnGetAsync()
    {
        await LoadReviews();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadReviews();

        if (_textAnalytics is null || string.IsNullOrWhiteSpace(InputText))
            return Page();

        Result = await _textAnalytics.AnalyzeSentimentAsync(InputText);
        return Page();
    }

    private async Task LoadReviews()
    {
        if (_dataService is not null)
            Reviews = await _dataService.GetReviewsAsync();
    }
}
