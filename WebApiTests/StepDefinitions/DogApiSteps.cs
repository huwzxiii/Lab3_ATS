using System.Text.Json;
using RestSharp;
using TechTalk.SpecFlow;
using WebApiTests.Models;
using WebApiTests.Support;

namespace WebApiTests.StepDefinitions;

[Binding]
public class DogApiSteps
{
    private const string BaseUrl = "https://dog.ceo/api";

    private readonly ApiContext _ctx;
    private readonly RestClient _client = new(BaseUrl);

    public DogApiSteps(ApiContext ctx)
    {
        _ctx = ctx;
    }

    private async Task SendAsync(string resource)
    {
        var request = new RestRequest(resource);
        var response = await _client.ExecuteAsync(request);
        ApiContext.Log(request, response);
        _ctx.LastResponse = response;
    }

    private DogResponse<T> Parse<T>() =>
        JsonSerializer.Deserialize<DogResponse<T>>(_ctx.LastResponse!.Content!)!;

    // ---------- When ----------

    [When(@"I request the list of all dog breeds")]
    public async Task WhenIRequestAllBreeds() => await SendAsync("/breeds/list/all");

    [When(@"I request a random dog image")]
    public async Task WhenIRequestARandomImage() => await SendAsync("/breeds/image/random");

    [When(@"I request (\d+) random dog images")]
    public async Task WhenIRequestRandomImages(int count) => await SendAsync($"/breeds/image/random/{count}");

    [When(@"I request the sub-breeds of ""(.*)""")]
    public async Task WhenIRequestSubBreeds(string breed) => await SendAsync($"/breed/{breed}/list");

    [When(@"I request a random image of breed ""(.*)""")]
    public async Task WhenIRequestBreedImage(string breed) => await SendAsync($"/breed/{breed}/images/random");

    // ---------- Then ----------

    [Then(@"the dog API response status code should be (\d+)")]
    public void ThenStatusCodeShouldBe(int expected)
    {
        Assert.That((int)_ctx.LastResponse!.StatusCode, Is.EqualTo(expected));
    }

    [Then(@"the dog API status should be ""(.*)""")]
    public void ThenStatusShouldBe(string status)
    {
        Assert.That(Parse<JsonElement>().Status, Is.EqualTo(status));
    }

    [Then(@"the breeds list should contain ""(.*)""")]
    public void ThenBreedsShouldContain(string breed)
    {
        var breeds = Parse<Dictionary<string, List<string>>>().Message!;
        Assert.That(breeds.Keys, Does.Contain(breed));
    }

    [Then(@"the image url should be a valid image link")]
    public void ThenImageUrlShouldBeValid()
    {
        var url = Parse<string>().Message!;
        Assert.That(Uri.TryCreate(url, UriKind.Absolute, out var uri), Is.True, $"Некоректний URL: {url}");
        Assert.That(uri!.Scheme, Is.EqualTo("https"));
        Assert.That(url, Does.EndWith(".jpg").Or.EndWith(".jpeg").Or.EndWith(".png"));
    }

    [Then(@"I should receive (\d+) image urls")]
    public void ThenIShouldReceiveImages(int count)
    {
        var urls = Parse<List<string>>().Message!;
        Assert.That(urls, Has.Count.EqualTo(count));
        Assert.That(urls, Is.All.StartWith("https://images.dog.ceo/"));
    }

    [Then(@"the sub-breeds list should contain ""(.*)""")]
    public void ThenSubBreedsShouldContain(string subBreed)
    {
        Assert.That(Parse<List<string>>().Message, Does.Contain(subBreed));
    }

    [Then(@"the image url should contain ""(.*)""")]
    public void ThenImageUrlShouldContain(string text)
    {
        Assert.That(Parse<string>().Message, Does.Contain(text));
    }
}
