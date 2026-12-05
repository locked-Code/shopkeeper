using System.Globalization;
using Microsoft.Data.Sqlite;

namespace ShopKeeper.Core;

/// <summary>
/// All the SQL lives here. The rest of the program calls methods like
/// GetAllProducts() or Sell() and never sees a connection or a SQL string.
/// Rules for every method:
///   1. "using" on every connection, command, reader and transaction.
///   2. Values from users ALWAYS go in as parameters (@name), never joined with +.
/// </summary>
public class ShopRepository
{
    private const int SqliteConstraintError = 19;   // UNIQUE, CHECK or FOREIGN KEY failed
    private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

    private readonly string _connectionString;

    /// <summary>Raised after a sale leaves a product with less than ShopSettings.LowStockLevel.</summary>
    public event EventHandler<LowStockEventArgs>? LowStock;

    public ShopRepository(string databasePath)
    {
        string fullPath = Path.GetFullPath(databasePath);
        string? folder = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(folder))
            Directory.CreateDirectory(folder);

        _connectionString = $"Data Source={fullPath};Foreign Keys=True";
        CreateTables();
        AddSampleProductsIfEmpty();
    }

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    private void CreateTables()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Products (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                Name      TEXT    NOT NULL UNIQUE,
                Category  TEXT    NOT NULL,
                PriceXaf  INTEGER NOT NULL CHECK (PriceXaf >= 0),
                Stock     INTEGER NOT NULL CHECK (Stock >= 0)
            );
            CREATE TABLE IF NOT EXISTS Sales (
                Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                ProductId    INTEGER NOT NULL REFERENCES Products(Id),
                ProductName  TEXT    NOT NULL,
                Quantity     INTEGER NOT NULL,
                UnitPriceXaf INTEGER NOT NULL,
                SoldAt       TEXT    NOT NULL
            );
            """;
        command.ExecuteNonQuery();
    }

    private void AddSampleProductsIfEmpty()
    {
        using (var connection = OpenConnection())
        using (var count = connection.CreateCommand())
        {
            count.CommandText = "SELECT COUNT(*) FROM Products";
            if (Convert.ToInt32(count.ExecuteScalar()) > 0)
                return;
        }

        // MAKE IT YOURS: replace these with products from your own shop.
        AddProduct(new Product("Rice 5kg", "Food", 4500, 20));
        AddProduct(new Product("Palm oil 1L", "Food", 1200, 7));
        AddProduct(new Product("Sugar 1kg", "Food", 900, 15));
        AddProduct(new Product("Mineral water 1.5L", "Drinks", 400, 30));
        AddProduct(new Product("Washing powder 500g", "Household", 800, 4));
    }

    // =====================================================================
    // Products
    // =====================================================================

    public List<Product> GetAllProducts()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Category, PriceXaf, Stock FROM Products ORDER BY Name";
        return ReadProducts(command);
    }

    /// <summary>Runs a SELECT of (Id, Name, Category, PriceXaf, Stock) and turns each row into a Product.</summary>
    private static List<Product> ReadProducts(SqliteCommand command)
    {
        var products = new List<Product>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            products.Add(new Product
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Category = reader.GetString(2),
                PriceXaf = reader.GetInt32(3),
                Stock = reader.GetInt32(4)
            });
        }
        return products;
    }

    public List<Product> LowStockProducts() =>
        GetAllProducts().Where(p => p.IsLowStock).OrderBy(p => p.Stock).ToList();

    public void AddProduct(Product product)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Products (Name, Category, PriceXaf, Stock)
            VALUES (@name, @category, @price, @stock);
            SELECT last_insert_rowid();
            """;
        command.Parameters.AddWithValue("@name", product.Name);
        command.Parameters.AddWithValue("@category", product.Category);
        command.Parameters.AddWithValue("@price", product.PriceXaf);
        command.Parameters.AddWithValue("@stock", product.Stock);

        try
        {
            product.Id = Convert.ToInt32(command.ExecuteScalar());
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == SqliteConstraintError)
        {
            throw new InvalidOperationException($"A product called {product.Name} already exists.");
        }
    }

    public void UpdateProduct(Product product)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Products
            SET Name = @name, Category = @category, PriceXaf = @price, Stock = @stock
            WHERE Id = @id
            """;
        command.Parameters.AddWithValue("@name", product.Name);
        command.Parameters.AddWithValue("@category", product.Category);
        command.Parameters.AddWithValue("@price", product.PriceXaf);
        command.Parameters.AddWithValue("@stock", product.Stock);
        command.Parameters.AddWithValue("@id", product.Id);

        try
        {
            command.ExecuteNonQuery();
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == SqliteConstraintError)
        {
            throw new InvalidOperationException($"A product called {product.Name} already exists.");
        }
    }

    public void DeleteProduct(int id)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Products WHERE Id = @id";
        command.Parameters.AddWithValue("@id", id);

        try
        {
            command.ExecuteNonQuery();
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == SqliteConstraintError)
        {
            throw new InvalidOperationException("This product has sales recorded, so it can't be deleted.");
        }
    }

    public List<Product> SearchProducts(string text)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Name, Category, PriceXaf, Stock
            FROM Products
            WHERE Name LIKE @pattern
            ORDER BY Name
            """;
        command.Parameters.AddWithValue("@pattern", "%" + text + "%");
        return ReadProducts(command);
    }

    // TODO M1 (Monday): add quantity to the product's stock.
    //   1. If quantity is 0 or less, throw new ArgumentException("Quantity must be at least 1.");
    //   2. Open a connection and create a command (copy the first lines of DeleteProduct).
    //   3. SQL: UPDATE Products SET Stock = Stock + @qty WHERE Id = @id
    //   4. Add the two parameters @qty and @id with AddWithValue.
    //   5. Run it with command.ExecuteNonQuery();
    public void Restock(int productId, int quantity) =>
        throw new NotImplementedException("TODO M1: Restock");

    // =====================================================================
    // Sales
    // =====================================================================

    /// <summary>
    /// Sells a product: checks the stock, reduces it and records the sale.
    /// The three steps run in ONE transaction: all of them are saved, or none.
    /// </summary>
    public Sale Sell(int productId, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be at least 1.");

        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        // 1. Read the product
        using var select = connection.CreateCommand();
        select.Transaction = transaction;
        select.CommandText = "SELECT Name, Category, PriceXaf, Stock FROM Products WHERE Id = @id";
        select.Parameters.AddWithValue("@id", productId);

        string name, category;
        int price, stock;
        using (var reader = select.ExecuteReader())
        {
            if (!reader.Read())
                throw new InvalidOperationException("Product not found.");
            name = reader.GetString(0);
            category = reader.GetString(1);
            price = reader.GetInt32(2);
            stock = reader.GetInt32(3);
        }

        if (quantity > stock)
            throw new InvalidOperationException($"Only {stock} of {name} left in stock.");

        // 2. Reduce the stock
        using var update = connection.CreateCommand();
        update.Transaction = transaction;
        update.CommandText = "UPDATE Products SET Stock = Stock - @qty WHERE Id = @id";
        update.Parameters.AddWithValue("@qty", quantity);
        update.Parameters.AddWithValue("@id", productId);
        update.ExecuteNonQuery();

        // 3. Record the sale
        var sale = new Sale
        {
            ProductId = productId,
            ProductName = name,
            Quantity = quantity,
            UnitPriceXaf = price,
            SoldAt = DateTime.Now
        };

        using var insert = connection.CreateCommand();
        insert.Transaction = transaction;
        insert.CommandText = """
            INSERT INTO Sales (ProductId, ProductName, Quantity, UnitPriceXaf, SoldAt)
            VALUES (@productId, @name, @qty, @price, @soldAt);
            SELECT last_insert_rowid();
            """;
        insert.Parameters.AddWithValue("@productId", productId);
        insert.Parameters.AddWithValue("@name", name);
        insert.Parameters.AddWithValue("@qty", quantity);
        insert.Parameters.AddWithValue("@price", price);
        insert.Parameters.AddWithValue("@soldAt", sale.SoldAt.ToString(DateFormat, CultureInfo.InvariantCulture));
        sale.Id = Convert.ToInt32(insert.ExecuteScalar());

        // 4. Save all three steps together. If anything above threw an exception,
        //    we never get here and "using" rolls the whole transaction back.
        transaction.Commit();

        // 5. Announce low stock to whoever subscribed (the window, the console...)
        int newStock = stock - quantity;
        if (newStock < ShopSettings.LowStockLevel)
        {
            var product = new Product(name, category, price, newStock) { Id = productId };
            LowStock?.Invoke(this, new LowStockEventArgs(product));
        }

        return sale;
    }

    public int SalesTotalFor(DateTime day)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COALESCE(SUM(Quantity * UnitPriceXaf), 0)
            FROM Sales
            WHERE date(SoldAt) = @day
            """;
        command.Parameters.AddWithValue("@day", day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public List<Sale> GetSales(DateTime day)
    {
        var sales = new List<Sale>();

        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, ProductId, ProductName, Quantity, UnitPriceXaf, SoldAt
            FROM Sales
            WHERE date(SoldAt) = @day
            ORDER BY SoldAt DESC
            """;
        command.Parameters.AddWithValue("@day", day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            sales.Add(new Sale
            {
                Id = reader.GetInt32(0),
                ProductId = reader.GetInt32(1),
                ProductName = reader.GetString(2),
                Quantity = reader.GetInt32(3),
                UnitPriceXaf = reader.GetInt32(4),
                SoldAt = DateTime.ParseExact(reader.GetString(5), DateFormat, CultureInfo.InvariantCulture)
            });
        }
        return sales;
    }

    // EXTRA M2 (optional): return the best-selling products as lines of text,
    // like "Rice 5kg: 12 sold, 54,000 FCFA".
    //   SQL: SELECT ProductName, SUM(Quantity) AS Sold, SUM(Quantity * UnitPriceXaf) AS Amount
    //        FROM Sales GROUP BY ProductName ORDER BY Sold DESC LIMIT @top
    //   Read each row like GetSales does, and add a line of text to the list.
    public List<string> BestSellers(int top = 5) =>
        throw new NotImplementedException("EXTRA M2: BestSellers");
}
