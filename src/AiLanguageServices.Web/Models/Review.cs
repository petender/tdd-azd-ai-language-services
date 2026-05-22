namespace AiLanguageServices.Web.Models;

public class Review
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string HotelId { get; set; } = "grand-azure-hotel";
    public string GuestId { get; set; } = string.Empty;
    public string GuestName { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public int Rating { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}
