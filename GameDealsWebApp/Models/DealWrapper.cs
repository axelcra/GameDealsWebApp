using System.Text.Json.Serialization;

namespace GameDealsWebApp.Models;

public class DealWrapper
{
    // this is taking the API return from CheapShark and turning into a Deal object which we can use.
    [JsonPropertyName("gameInfo")]
    public Deal GameInfo { get; set; } = null!;
}