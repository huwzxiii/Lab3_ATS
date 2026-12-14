using RestSharp;
using WebApiTests.Models;

namespace WebApiTests.Support;

// Спільний стан сценарію. SpecFlow створює один екземпляр на сценарій
// і передає його в класи кроків через конструктор (context injection).
public class ApiContext
{
    public RestClient? Client { get; set; }
    public RestResponse? LastResponse { get; set; }

    public string? Token { get; set; }
    public int BookingId { get; set; }
    public Booking? SentBooking { get; set; }

    public static void Log(RestRequest request, RestResponse response)
    {
        var body = response.Content ?? "";
        if (body.Length > 300) body = body[..300] + "...";
        Console.WriteLine($"--> {request.Method.ToString().ToUpper()} {response.ResponseUri}");
        Console.WriteLine($"<-- {(int)response.StatusCode} {response.StatusCode}");
        Console.WriteLine($"    {body}");
    }
}
