using Microsoft.Azure.Cosmos;
using AiLanguageServices.Web.Models;
using System.Text.Json;

namespace AiLanguageServices.Web.Services;

public class CosmosDataService
{
    private readonly CosmosClient _client;
    private readonly string _databaseName;
    private Database? _database;
    private Container? _bookingsContainer;
    private Container? _reviewsContainer;
    private Container? _aiResultsContainer;

    public CosmosDataService(CosmosClient client, IConfiguration configuration)
    {
        _client = client;
        _databaseName = configuration["AZURE_COSMOS_DATABASE"] ?? "hoteldb";
    }

    private async Task EnsureInitializedAsync()
    {
        if (_database is not null) return;

        _database = _client.GetDatabase(_databaseName);
        _bookingsContainer = _database.GetContainer("bookings");
        _reviewsContainer = _database.GetContainer("reviews");
        _aiResultsContainer = _database.GetContainer("airesults");
    }

    public async Task<List<Booking>> GetBookingsAsync(string? guestId = null)
    {
        await EnsureInitializedAsync();
        var query = guestId is not null
            ? new QueryDefinition("SELECT * FROM c WHERE c.guestId = @guestId").WithParameter("@guestId", guestId)
            : new QueryDefinition("SELECT * FROM c");

        var results = new List<Booking>();
        using var iterator = _bookingsContainer!.GetItemQueryIterator<Booking>(query);
        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            results.AddRange(response);
        }
        return results;
    }

    public async Task<Booking?> GetBookingAsync(string id, string guestId)
    {
        await EnsureInitializedAsync();
        try
        {
            var response = await _bookingsContainer!.ReadItemAsync<Booking>(id, new PartitionKey(guestId));
            return response.Resource;
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task CreateBookingAsync(Booking booking)
    {
        await EnsureInitializedAsync();
        await _bookingsContainer!.CreateItemAsync(booking, new PartitionKey(booking.GuestId));
    }

    public async Task<List<Review>> GetReviewsAsync()
    {
        await EnsureInitializedAsync();
        var query = new QueryDefinition("SELECT * FROM c ORDER BY c.submittedAt DESC");
        var results = new List<Review>();
        using var iterator = _reviewsContainer!.GetItemQueryIterator<Review>(query);
        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            results.AddRange(response);
        }
        return results;
    }

    public async Task<Review?> GetReviewAsync(string id, string hotelId)
    {
        await EnsureInitializedAsync();
        try
        {
            var response = await _reviewsContainer!.ReadItemAsync<Review>(id, new PartitionKey(hotelId));
            return response.Resource;
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task CreateReviewAsync(Review review)
    {
        await EnsureInitializedAsync();
        await _reviewsContainer!.CreateItemAsync(review, new PartitionKey(review.HotelId));
    }

    public async Task SaveAiResultAsync(AiResult result)
    {
        await EnsureInitializedAsync();
        await _aiResultsContainer!.UpsertItemAsync(result, new PartitionKey(result.ReviewId));
    }

    public async Task<List<AiResult>> GetAiResultsAsync(string? reviewId = null)
    {
        await EnsureInitializedAsync();
        var query = reviewId is not null
            ? new QueryDefinition("SELECT * FROM c WHERE c.reviewId = @reviewId").WithParameter("@reviewId", reviewId)
            : new QueryDefinition("SELECT * FROM c");

        var results = new List<AiResult>();
        using var iterator = _aiResultsContainer!.GetItemQueryIterator<AiResult>(query);
        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            results.AddRange(response);
        }
        return results;
    }

    public async Task SeedDataAsync()
    {
        await EnsureInitializedAsync();

        // Check if data already exists
        var existingBookings = await GetBookingsAsync();
        if (existingBookings.Count > 0) return;

        var seedPath = Path.Combine(AppContext.BaseDirectory, "SeedData");

        var bookingsJson = await File.ReadAllTextAsync(Path.Combine(seedPath, "bookings.json"));
        var bookings = JsonSerializer.Deserialize<List<Booking>>(bookingsJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        if (bookings is not null)
        {
            foreach (var booking in bookings)
                await _bookingsContainer!.UpsertItemAsync(booking, new PartitionKey(booking.GuestId));
        }

        var reviewsJson = await File.ReadAllTextAsync(Path.Combine(seedPath, "reviews.json"));
        var reviews = JsonSerializer.Deserialize<List<Review>>(reviewsJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        if (reviews is not null)
        {
            foreach (var review in reviews)
                await _reviewsContainer!.UpsertItemAsync(review, new PartitionKey(review.HotelId));
        }
    }
}
