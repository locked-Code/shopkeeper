namespace ShopKeeper.Core;

/// <summary>
/// One product the shop sells. The class protects its own data:
/// it refuses an empty name, a negative price and (after TODO A1) a negative stock.
/// </summary>
public class Product
{
    private string _name = "";
    private int _priceXaf;

    public int Id { get; set; }

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Product name is required.");
            _name = value.Trim();
        }
    }

    public string Category { get; set; } = "Other";

    public int PriceXaf
    {
        get => _priceXaf;
        set
        {
            if (value < 0)
                throw new ArgumentException("Price cannot be negative.");
            _priceXaf = value;
        }
    }

    // TODO A1: stock must never be negative. Turn this auto-property into a full
    // property with a private field and a check, exactly like PriceXaf above.
    public int Stock { get; set; }

    // Read-only property, calculated every time it is read.
    public bool IsLowStock => Stock < ShopSettings.LowStockLevel;

    // TODO A2: return the value of this product on the shelf (price x stock).
    public int StockValueXaf => 0;

    // Empty constructor: the grid and the database code create products with it.
    public Product() { }

    public Product(string name, string category, int priceXaf, int stock)
    {
        Name = name;
        Category = category;
        PriceXaf = priceXaf;
        Stock = stock;
    }

    // TODO A3: return text like "Rice 5kg (4,500 FCFA, stock 20)".
    // Hint: $"{Name} ({PriceXaf:N0} FCFA, ...)"
    public override string ToString() => Name;
}
