using System.Text.Json.Serialization;

namespace WebApiTests.Models;

public class BookingDates
{
    [JsonPropertyName("checkin")]
    public string CheckIn { get; set; } = "";

    [JsonPropertyName("checkout")]
    public string CheckOut { get; set; } = "";
}

public class Booking
{
    [JsonPropertyName("firstname")]
    public string FirstName { get; set; } = "";

    [JsonPropertyName("lastname")]
    public string LastName { get; set; } = "";

    [JsonPropertyName("totalprice")]
    public int TotalPrice { get; set; }

    [JsonPropertyName("depositpaid")]
    public bool DepositPaid { get; set; }

    [JsonPropertyName("bookingdates")]
    public BookingDates BookingDates { get; set; } = new();

    [JsonPropertyName("additionalneeds")]
    public string? AdditionalNeeds { get; set; }
}

// Відповідь на POST /booking
public class CreatedBooking
{
    [JsonPropertyName("bookingid")]
    public int BookingId { get; set; }

    [JsonPropertyName("booking")]
    public Booking Booking { get; set; } = new();
}

// Елемент списку GET /booking
public class BookingId
{
    [JsonPropertyName("bookingid")]
    public int Id { get; set; }
}

public class AuthRequest
{
    [JsonPropertyName("username")]
    public string Username { get; set; } = "";

    [JsonPropertyName("password")]
    public string Password { get; set; } = "";
}

public class AuthResponse
{
    [JsonPropertyName("token")]
    public string? Token { get; set; }

    [JsonPropertyName("reason")]
    public string? Reason { get; set; }
}
