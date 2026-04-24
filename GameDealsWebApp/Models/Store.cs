using System.Text.Json.Serialization;

namespace GameDealsWebApp.Models;

public class Store
{
    [JsonPropertyName("storeID")]
    public string StoreId { get; set; } = null!;

    [JsonPropertyName("storeName")]
    public string StoreName { get; set; } = null!;

    [JsonPropertyName("isActive")]
    public int IsActive { get; set; }

    [JsonPropertyName("images")]
    public StoreImages? Images { get; set; }
}

public class StoreImages
{
    [JsonPropertyName("banner")]
    public string Banner { get; set; } = null!;

    [JsonPropertyName("logo")]
    public string Logo { get; set; } = null!;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = null!;
}