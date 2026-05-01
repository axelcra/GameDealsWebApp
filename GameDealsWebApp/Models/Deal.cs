using System.Text.Json.Serialization;

namespace GameDealsWebApp.Models;

public class Deal
{
    // All of the information we get from CheapShark
    [JsonPropertyName("dealID")]
    public string DealId { get; set; } = null!;

    [JsonPropertyName("gameID")]
    public string GameId { get; set; } = null!;

    [JsonPropertyName("title")]
    public string Title { get; set; } = null!;

    [JsonPropertyName("storeID")]
    public string StoreId { get; set; } = null!;

    [JsonPropertyName("salePrice")]
    public string SalePrice { get; set; } = null!;

    [JsonPropertyName("normalPrice")]
    public string NormalPrice { get; set; } = null!;

    [JsonPropertyName("savings")]
    public string Savings { get; set; } = null!;

    [JsonPropertyName("metacriticScore")]
    public string MetacriticScore { get; set; } = null!;

    [JsonPropertyName("steamRatingPercent")]
    public string SteamRatingPercent { get; set; } = null!;

    [JsonPropertyName("steamRatingText")]
    public string SteamRatingText { get; set; } = null!;

    [JsonPropertyName("thumb")]
    public string Thumb { get; set; } = null!;

    [JsonPropertyName("retailPrice")]
    public string RetailPrice { get; set; } = null!;

    public int SavingsAsInt()
    {
        return (int)decimal.Parse(Savings);
    }
}