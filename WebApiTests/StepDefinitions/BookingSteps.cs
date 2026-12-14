using System.Net;
using System.Text.Json;
using RestSharp;
using TechTalk.SpecFlow;
using WebApiTests.Models;
using WebApiTests.Support;

namespace WebApiTests.StepDefinitions;

[Binding]
public class BookingSteps
{
    private const string BaseUrl = "https://restful-booker.herokuapp.com";

    private readonly ApiContext _ctx;

    public BookingSteps(ApiContext ctx)
    {
        _ctx = ctx;
    }

    private async Task<RestResponse> SendAsync(RestRequest request)
    {
        request.AddHeader("Accept", "application/json");
        var response = await _ctx.Client!.ExecuteAsync(request);
        ApiContext.Log(request, response);
        _ctx.LastResponse = response;
        return response;
    }

    private static T Parse<T>(RestResponse response) =>
        JsonSerializer.Deserialize<T>(response.Content!)!;

    private static Booking BookingFromTable(Table table)
    {
        var row = table.Rows[0];
        return new Booking
        {
            FirstName = row["firstname"],
            LastName = row["lastname"],
            TotalPrice = int.Parse(row["totalprice"]),
            DepositPaid = bool.Parse(row["depositpaid"]),
            BookingDates = new BookingDates { CheckIn = row["checkin"], CheckOut = row["checkout"] },
            AdditionalNeeds = row["additionalneeds"]
        };
    }

    private static Booking DefaultBooking(string firstName, string lastName) => new()
    {
        FirstName = firstName,
        LastName = lastName,
        TotalPrice = 200,
        DepositPaid = true,
        BookingDates = new BookingDates { CheckIn = "2026-11-01", CheckOut = "2026-11-03" },
        AdditionalNeeds = "None"
    };

    private async Task CreateBookingAsync(Booking booking)
    {
        var request = new RestRequest("/booking", Method.Post).AddJsonBody(booking);
        var response = await SendAsync(request);
        _ctx.SentBooking = booking;
        if (response.StatusCode == HttpStatusCode.OK)
            _ctx.BookingId = Parse<CreatedBooking>(response).BookingId;
    }

    // ---------- Given ----------

    [Given(@"the Restful Booker API is available")]
    public async Task GivenTheApiIsAvailable()
    {
        _ctx.Client = new RestClient(BaseUrl);
        var response = await SendAsync(new RestRequest("/ping"));
        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created), "API /ping не відповідає");
    }

    [Given(@"a booking exists for ""(.*)"" ""(.*)""")]
    public async Task GivenABookingExists(string firstName, string lastName)
    {
        await CreateBookingAsync(DefaultBooking(firstName, lastName));
        Assert.That(_ctx.BookingId, Is.GreaterThan(0), "Не вдалося створити бронювання");
    }

    [Given(@"I am authorized")]
    public async Task GivenIAmAuthorized()
    {
        await WhenIRequestAToken("admin", "password123");
        _ctx.Token = Parse<AuthResponse>(_ctx.LastResponse!).Token;
        Assert.That(_ctx.Token, Is.Not.Null.And.Not.Empty);
    }

    // ---------- When ----------

    [When(@"I request a token with username ""(.*)"" and password ""(.*)""")]
    public async Task WhenIRequestAToken(string username, string password)
    {
        var request = new RestRequest("/auth", Method.Post)
            .AddJsonBody(new AuthRequest { Username = username, Password = password });
        await SendAsync(request);
    }

    [When(@"I create a booking with the following data")]
    public async Task WhenICreateABookingWithData(Table table)
    {
        await CreateBookingAsync(BookingFromTable(table));
    }

    [When(@"I create a booking for ""(.*)"" ""(.*)"" with price (\d+) and deposit (true|false)")]
    public async Task WhenICreateABookingFor(string firstName, string lastName, int price, bool deposit)
    {
        var booking = DefaultBooking(firstName, lastName);
        booking.TotalPrice = price;
        booking.DepositPaid = deposit;
        await CreateBookingAsync(booking);
    }

    [When(@"I request the list of bookings")]
    public async Task WhenIRequestTheListOfBookings()
    {
        await SendAsync(new RestRequest("/booking"));
    }

    [When(@"I search bookings by first name ""(.*)"" and last name ""(.*)""")]
    public async Task WhenISearchBookings(string firstName, string lastName)
    {
        var request = new RestRequest("/booking")
            .AddQueryParameter("firstname", firstName)
            .AddQueryParameter("lastname", lastName);
        await SendAsync(request);
    }

    [When(@"I get the booking by its id")]
    public async Task WhenIGetTheBookingById()
    {
        await SendAsync(new RestRequest($"/booking/{_ctx.BookingId}"));
    }

    [When(@"I update the booking with the following data")]
    public async Task WhenIUpdateTheBooking(Table table)
    {
        var request = new RestRequest($"/booking/{_ctx.BookingId}", Method.Put)
            .AddHeader("Cookie", $"token={_ctx.Token}")
            .AddJsonBody(BookingFromTable(table));
        await SendAsync(request);
    }

    [When(@"I partially update the booking first name to ""(.*)""")]
    public async Task WhenIPartiallyUpdateTheBooking(string firstName)
    {
        var request = new RestRequest($"/booking/{_ctx.BookingId}", Method.Patch)
            .AddHeader("Cookie", $"token={_ctx.Token}")
            .AddJsonBody(new { firstname = firstName });
        await SendAsync(request);
    }

    [When(@"I update the booking first name to ""(.*)"" without a token")]
    public async Task WhenIUpdateWithoutToken(string firstName)
    {
        var request = new RestRequest($"/booking/{_ctx.BookingId}", Method.Patch)
            .AddJsonBody(new { firstname = firstName });
        await SendAsync(request);
    }

    [When(@"I delete the booking")]
    public async Task WhenIDeleteTheBooking()
    {
        var request = new RestRequest($"/booking/{_ctx.BookingId}", Method.Delete)
            .AddHeader("Cookie", $"token={_ctx.Token}");
        await SendAsync(request);
    }

    // ---------- Then ----------

    [Then(@"the response status code should be (\d+)")]
    public void ThenTheStatusCodeShouldBe(int expected)
    {
        Assert.That((int)_ctx.LastResponse!.StatusCode, Is.EqualTo(expected));
    }

    [Then(@"the response should contain a token")]
    public void ThenTheResponseShouldContainAToken()
    {
        var auth = Parse<AuthResponse>(_ctx.LastResponse!);
        Assert.That(auth.Token, Is.Not.Null.And.Not.Empty);
    }

    [Then(@"the response reason should be ""(.*)""")]
    public void ThenTheResponseReasonShouldBe(string reason)
    {
        var auth = Parse<AuthResponse>(_ctx.LastResponse!);
        Assert.That(auth.Token, Is.Null);
        Assert.That(auth.Reason, Is.EqualTo(reason));
    }

    [Then(@"the response should contain a booking id")]
    public void ThenTheResponseShouldContainABookingId()
    {
        Assert.That(_ctx.BookingId, Is.GreaterThan(0));
    }

    [Then(@"the created booking should match the sent data")]
    public void ThenTheCreatedBookingShouldMatch()
    {
        var actual = Parse<CreatedBooking>(_ctx.LastResponse!).Booking;
        var expected = _ctx.SentBooking!;
        Assert.Multiple(() =>
        {
            Assert.That(actual.FirstName, Is.EqualTo(expected.FirstName));
            Assert.That(actual.LastName, Is.EqualTo(expected.LastName));
            Assert.That(actual.TotalPrice, Is.EqualTo(expected.TotalPrice));
            Assert.That(actual.DepositPaid, Is.EqualTo(expected.DepositPaid));
            Assert.That(actual.BookingDates.CheckIn, Is.EqualTo(expected.BookingDates.CheckIn));
            Assert.That(actual.BookingDates.CheckOut, Is.EqualTo(expected.BookingDates.CheckOut));
            Assert.That(actual.AdditionalNeeds, Is.EqualTo(expected.AdditionalNeeds));
        });
    }

    [Then(@"the list of bookings should not be empty")]
    public void ThenTheListShouldNotBeEmpty()
    {
        var list = Parse<List<BookingId>>(_ctx.LastResponse!);
        Assert.That(list, Is.Not.Empty);
    }

    [Then(@"the search result should contain the created booking")]
    public void ThenTheSearchResultShouldContainTheBooking()
    {
        var ids = Parse<List<BookingId>>(_ctx.LastResponse!).Select(b => b.Id);
        Assert.That(ids, Does.Contain(_ctx.BookingId));
    }

    // GET/PUT/PATCH повертають сам об'єкт, POST - обгортку { bookingid, booking }
    private Booking CurrentBooking()
    {
        var content = _ctx.LastResponse!.Content!;
        return content.Contains("\"bookingid\"")
            ? JsonSerializer.Deserialize<CreatedBooking>(content)!.Booking
            : JsonSerializer.Deserialize<Booking>(content)!;
    }

    [Then(@"the booking first name should be ""(.*)""")]
    public void ThenTheFirstNameShouldBe(string firstName)
    {
        Assert.That(CurrentBooking().FirstName, Is.EqualTo(firstName));
    }

    [Then(@"the booking last name should be ""(.*)""")]
    public void ThenTheLastNameShouldBe(string lastName)
    {
        Assert.That(CurrentBooking().LastName, Is.EqualTo(lastName));
    }

    [Then(@"the booking total price should be (\d+)")]
    public void ThenTheTotalPriceShouldBe(int price)
    {
        Assert.That(CurrentBooking().TotalPrice, Is.EqualTo(price));
    }
}
