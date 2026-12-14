using System.Text.Json.Serialization;

namespace WebApiTests.Models;

// Dog CEO API завжди повертає { "message": ..., "status": "success" | "error" }
public class DogResponse<T>
{
    [JsonPropertyName("message")]
    public T? Message { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; } = "";

    [JsonPropertyName("code")]
    public int? Code { get; set; }
}
