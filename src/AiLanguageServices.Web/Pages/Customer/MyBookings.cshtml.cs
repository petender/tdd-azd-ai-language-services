using Microsoft.AspNetCore.Mvc.RazorPages;
using AiLanguageServices.Web.Models;
using AiLanguageServices.Web.Services;

namespace AiLanguageServices.Web.Pages.Customer;

public class MyBookingsModel : PageModel
{
    private readonly CosmosDataService? _dataService;

    public MyBookingsModel(CosmosDataService? dataService = null)
    {
        _dataService = dataService;
    }

    public List<Booking> Bookings { get; set; } = [];

    public async Task OnGetAsync()
    {
        if (_dataService is not null)
        {
            Bookings = await _dataService.GetBookingsAsync();
        }
    }
}
