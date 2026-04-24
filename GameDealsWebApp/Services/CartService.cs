using GameDealsWebApp.Models;

namespace GameDealsWebApp.Services;

public class CartItem
{
    public string GameId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string SalePrice { get; set; } = string.Empty;
    public string StoreId { get; set; } = string.Empty;
}

public class CartService
{
    private readonly List<CartItem> _items = new();

    public IReadOnlyList<CartItem> Items => _items;

    public void AddToCart(CartItem item)
    {
        if (_items.Any(i => i.GameId == item.GameId && i.StoreId == item.StoreId))
            return;
        _items.Add(item);
    }

    public void RemoveFromCart(CartItem item)
    {
        _items.Remove(item);
    }

    public void Clear() => _items.Clear();

    public decimal Total() => _items.Sum(i => decimal.TryParse(i.SalePrice, out var price) ? price : 0);
}