using System.Text.Json.Serialization;

namespace GameDealsWebApp.Models;

public class Game
{
    [JsonPropertyName("info")]
    public GameInfo? Info { get; set; }

    [JsonPropertyName("deals")]
    public GameDeal[] Deals { get; set; } = Array.Empty<GameDeal>();
}

public class GameInfo
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = null!;

    [JsonPropertyName("steamAppID")]
    public string SteamAppId { get; set; } = null!;

    [JsonPropertyName("thumb")]
    public string Thumb { get; set; } = null!;
}

public class GameDeal
{
    [JsonPropertyName("dealID")]
    public string DealId { get; set; } = null!;

    [JsonPropertyName("price")]
    public string Price { get; set; } = null!;

    [JsonPropertyName("retailPrice")]
    public string RetailPrice { get; set; } = null!;
}