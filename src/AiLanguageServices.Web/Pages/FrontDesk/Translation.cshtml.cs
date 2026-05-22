using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AiLanguageServices.Web.Models;
using AiLanguageServices.Web.Services;

namespace AiLanguageServices.Web.Pages.FrontDesk;

public class TranslationModel : PageModel
{
    private readonly TranslationService? _translationService;
    private readonly CosmosDataService? _dataService;

    public TranslationModel(TranslationService? translationService = null, CosmosDataService? dataService = null)
    {
        _translationService = translationService;
        _dataService = dataService;
    }

    [BindProperty]
    public string InputText { get; set; } = string.Empty;

    [BindProperty]
    public string TargetLanguage { get; set; } = "en";

    public TranslationResult? Result { get; set; }
    public Dictionary<string, string> Languages => TranslationService.GetSupportedLanguages();
    public List<Review> SampleReviews { get; set; } = [];

    public async Task OnGetAsync()
    {
        await LoadSamples();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadSamples();

        if (_translationService is null || string.IsNullOrWhiteSpace(InputText))
            return Page();

        Result = await _translationService.TranslateAsync(InputText, TargetLanguage);
        return Page();
    }

    private async Task LoadSamples()
    {
        if (_dataService is not null)
        {
            var all = await _dataService.GetReviewsAsync();
            SampleReviews = all.Where(r => r.Language != "en").Take(5).ToList();
        }
    }
}
