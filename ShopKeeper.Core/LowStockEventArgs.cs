namespace ShopKeeper.Core;

/// <summary>The details sent with the LowStock event: which product is running out.</summary>
public class LowStockEventArgs : EventArgs
{
    public Product Product { get; }

    public LowStockEventArgs(Product product) => Product = product;
}
