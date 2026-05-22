using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AiLanguageServices.Web.Models;
using AiLanguageServices.Web.Services;

namespace AiLanguageServices.Web.Pages.BackOffice;

public class EntitiesModel : PageModel
{
    private readonly TextAnalyticsService? _textAnalytics;
    private readonly CosmosDataService? _dataService;

    public EntitiesModel(TextAnalyticsService? textAnalytics = null, CosmosDataService? dataService = null)
    {
        _textAnalytics = textAnalytics;
        _dataService = dataService;
    }

    [BindProperty]
    public string InputText { get; set; } = string.Empty;

    public List<EntityResult> Entities { get; set; } = [];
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

        Entities = await _textAnalytics.RecognizeEntitiesAsync(InputText);
        return Page();
    }

    private async Task LoadReviews()
    {
        if (_dataService is not null)
        {
            var all = await _dataService.GetReviewsAsync();
            Reviews = all.Where(r => r.Language == "en").ToList();
        }
    }
}
