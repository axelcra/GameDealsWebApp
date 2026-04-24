using System.Text.Json.Serialization;

namespace GameDealsWebApp.Models;

public class DealWrapper
{
    [JsonPropertyName("gameInfo")]
    public Deal GameInfo { get; set; } = null!;
}