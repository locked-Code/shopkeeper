namespace ShopKeeper.Core;

/// <summary>
/// Settings for the whole solution. The desktop app, the web app and the
/// playground all read these, so you change them in one place only.
/// </summary>
public static class ShopSettings
{
    // MAKE IT YOURS: give your shop a name. It appears in window titles and on the web.
    public const string ShopName = "ShopKeeper";

    // MAKE IT YOURS: the categories your shop uses.
    public static readonly string[] Categories = { "Food", "Drinks", "Household", "Other" };

    // A product with less stock than this is "low on stock".
    public const int LowStockLevel = 5;

    // Where the database file lives. If several students share one lab computer,
    // give each student their own file, for example C:\SE401\Data\UBa23E001.db
    public const string DatabasePath = @"C:\SE401\Data\shop.db";
}
