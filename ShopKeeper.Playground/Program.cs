using ShopKeeper.Core;

// =====================================================================
// SATURDAY PLAYGROUND
// Try the Core classes in a console before we build any windows.
// To run it: right-click ShopKeeper.Playground > Set as Startup Project, then press F5.
// The database file is deleted on every run, so you always start fresh.
// =====================================================================

const string DatabaseFile = "playground.db";
File.Delete(DatabaseFile);
var repo = new ShopRepository(DatabaseFile);

// When a product runs low, the repository raises its LowStock event and this method runs.
repo.LowStock += OnLowStock;

Console.WriteLine($"=== {ShopSettings.ShopName} playground ===");
Console.WriteLine();

// ---------------------------------------------------------------------
// 1. Objects. Each line printed is one Product object, printed with ToString().
//    After TODO A3 (in Product.cs) you also see the price and the stock.
// ---------------------------------------------------------------------
foreach (Product p in repo.GetAllProducts())
    Console.WriteLine(p);
Console.WriteLine();

// ---------------------------------------------------------------------
// 2. Creating objects with a constructor
// ---------------------------------------------------------------------
// TODO P1: add two products that your own shop sells. Example:
//     repo.AddProduct(new Product("Plantain (bunch)", "Food", 2500, 6));

// ---------------------------------------------------------------------
// 3. Bad data is refused (the Product class throws an exception)
// ---------------------------------------------------------------------
try
{
    var bad = new Product("", "Food", 1000, 3);   // empty name
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Refused: {ex.Message}");
}

// TODO P2: copy the try/catch above and change it to create a product with stock -5.
//   Before you finish TODO A1, nothing is printed (the bad stock is accepted).
//   After TODO A1, you see "Refused: Stock cannot be negative."
Console.WriteLine();

// ---------------------------------------------------------------------
// 4. Selling. Palm oil starts with 7. Selling 3 leaves 4, which is low,
//    so the LowStock event fires and OnLowStock (at the bottom) prints a warning.
// ---------------------------------------------------------------------
Product oil = repo.GetAllProducts().First(p => p.Name == "Palm oil 1L");
Sale sale = repo.Sell(oil.Id, 3);
Console.WriteLine($"Sold {sale.Quantity} x {sale.ProductName}: {Money.Format(sale.TotalXaf)}");

// TODO P3: try to sell 100 palm oil. Put it in a try/catch that catches
//   InvalidOperationException and prints "Sale refused: " + the message.
Console.WriteLine();

// ---------------------------------------------------------------------
// 5. LINQ: asking questions about a list (finished example, just read and run it)
// ---------------------------------------------------------------------
List<Product> products = repo.GetAllProducts();

Console.WriteLine($"Number of products:  {products.Count}");
Console.WriteLine($"Total stock value:   {Money.Format(products.Sum(p => p.StockValueXaf))}");

Product mostExpensive = products.OrderByDescending(p => p.PriceXaf).First();
Console.WriteLine($"Most expensive:      {mostExpensive.Name}");

Console.WriteLine("Cheaper than 1,000 FCFA:");
foreach (Product p in products.Where(p => p.PriceXaf < 1000))
    Console.WriteLine($"  {p.Name}");

// ---------------------------------------------------------------------
// The event handler: runs every time the repository raises LowStock
// ---------------------------------------------------------------------
void OnLowStock(object? sender, LowStockEventArgs e)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"WARNING: {e.Product.Name} has only {e.Product.Stock} left!");
    Console.ResetColor();
}
