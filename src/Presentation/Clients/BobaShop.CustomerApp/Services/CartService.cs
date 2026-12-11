namespace BobaShop.CustomerApp.Services;

/// <summary>Quản lý giỏ hàng của phiên làm việc hiện tại và phát sự kiện khi giỏ thay đổi.</summary>
public sealed class CartService
{
    public static CartService Current { get; } = new();

    private readonly List<CartItem> _items = new();

    private CartService() { }

    public IReadOnlyList<CartItem> Items => _items;

    public int TotalQuantity => _items.Sum(i => i.Quantity);

    public decimal SelectedSubtotal => _items.Where(i => i.IsSelected).Sum(i => i.TotalPrice);

    public event EventHandler? CartChanged;

    public void AddItem(CartItem newItem)
    {
        var newToppingsKey = BuildToppingKey(newItem.Toppings);
        var existing = _items.FirstOrDefault(i =>
            i.ProductID == newItem.ProductID &&
            string.Equals(i.Size, newItem.Size, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(i.SugarLevel, newItem.SugarLevel, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(i.IceLevel, newItem.IceLevel, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(i.Note.Trim(), newItem.Note.Trim(), StringComparison.OrdinalIgnoreCase) &&
            BuildToppingKey(i.Toppings) == newToppingsKey);

        if (existing is not null)
        {
            existing.Quantity += newItem.Quantity;
            existing.IsSelected = true;
        }
        else
        {
            _items.Add(newItem);
        }

        NotifyChanged();
    }

    public void RemoveItem(CartItem item)
    {
        if (_items.Remove(item))
        {
            NotifyChanged();
        }
    }

    public void ClearSelected()
    {
        _items.RemoveAll(i => i.IsSelected);
        NotifyChanged();
    }

    public void ClearAll()
    {
        _items.Clear();
        NotifyChanged();
    }

    public void NotifyChanged() => CartChanged?.Invoke(this, EventArgs.Empty);

    private static string BuildToppingKey(IEnumerable<CartTopping>? toppings)
    {
        if (toppings is null) return string.Empty;
        return string.Join("|", toppings
            .Select(t => t.ToppingName.Trim().ToLowerInvariant())
            .OrderBy(name => name));
    }
}