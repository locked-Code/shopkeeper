namespace ShopKeeper.Core;

/// <summary>
/// One sale of one product. The sale keeps its own copy of the name and price,
/// so old sales still show what the customer paid after a price change.
/// </summary>
public class Sale
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public int Quantity { get; set; }
    public int UnitPriceXaf { get; set; }
    public DateTime SoldAt { get; set; } = DateTime.Now;

    // TODO A4: return the amount the customer paid for this sale.
    public int TotalXaf => 0;
}
