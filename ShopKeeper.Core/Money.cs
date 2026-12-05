namespace ShopKeeper.Core;

/// <summary>Helper for showing amounts of money. Static: call it as Money.Format(4500).</summary>
public static class Money
{
    public static string Format(int xaf) => $"{xaf:N0} FCFA";
}
