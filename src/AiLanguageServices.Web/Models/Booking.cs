namespace AiLanguageServices.Web.Models;

public class Booking
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string GuestId { get; set; } = string.Empty;
    public string GuestName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string RoomType { get; set; } = string.Empty;
    public int RoomNumber { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public int Guests { get; set; } = 1;
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = "Confirmed";
    public string SpecialRequests { get; set; } = string.Empty;
}
