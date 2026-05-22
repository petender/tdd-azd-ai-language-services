using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AiLanguageServices.Web.Models;
using AiLanguageServices.Web.Services;

namespace AiLanguageServices.Web.Pages.Customer;

public class SubmitReviewModel : PageModel
{
    private readonly CosmosDataService? _dataService;

    public SubmitReviewModel(CosmosDataService? dataService = null)
    {
        _dataService = dataService;
    }

    [BindProperty]
    public Review Review { get; set; } = new();

    public string? SuccessMessage { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        Review.GuestId = $"guest-{Guid.NewGuid().ToString()[..8]}";
        Review.SubmittedAt = DateTime.UtcNow;

        if (_dataService is not null)
        {
            await _dataService.CreateReviewAsync(Review);
        }

        SuccessMessage = "Thank you! Your review has been submitted successfully.";
        Review = new Review();
        return Page();
    }
}
