using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AiLanguageServices.Web.Models;
using AiLanguageServices.Web.Services;

namespace AiLanguageServices.Web.Pages.Customer;

public class BookModel : PageModel
{
    private readonly CosmosDataService? _dataService;

    public BookModel(CosmosDataService? dataService = null)
    {
        _dataService = dataService;
    }

    [BindProperty]
    public Booking Booking { get; set; } = new();

    public string? SuccessMessage { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        Booking.GuestId = $"guest-{Guid.NewGuid().ToString()[..8]}";
        Booking.RoomNumber = Random.Shared.Next(100, 999);
        var nights = (Booking.CheckOut - Booking.CheckIn).Days;
        Booking.TotalPrice = nights * GetRoomRate(Booking.RoomType);

        if (_dataService is not null)
        {
            await _dataService.CreateBookingAsync(Booking);
        }

        SuccessMessage = $"Booking confirmed! Room {Booking.RoomNumber} ({Booking.RoomType}) for {nights} nights. Total: ${Booking.TotalPrice:N2}";
        Booking = new Booking();
        return Page();
    }

    private static decimal GetRoomRate(string roomType) => roomType switch
    {
        "Standard Room" => 175m,
        "Deluxe Room" => 350m,
        "Deluxe Suite" => 400m,
        "Executive Suite" => 500m,
        "Family Room" => 400m,
        "Penthouse Suite" => 1050m,
        _ => 200m
    };
}
