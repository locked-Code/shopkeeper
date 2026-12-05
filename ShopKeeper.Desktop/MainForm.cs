using ShopKeeper.Core;

namespace ShopKeeper.Desktop;

public partial class MainForm : Form
{
    // One repository for the whole window. Every handler uses it.
    private readonly ShopRepository _repo = new(ShopSettings.DatabasePath);

    public MainForm()
    {
        InitializeComponent();
        Text = ShopSettings.ShopName;
        _repo.LowStock += Repo_LowStock;
    }

    private void MainForm_Load(object sender, EventArgs e) => ShowProducts();

    // =====================================================================
    // The grid
    // =====================================================================

    private void ShowProducts()
    {
        string text = searchTextBox.Text.Trim();

        List<Product> products = text == ""
            ? _repo.GetAllProducts()
            : _repo.SearchProducts(text);

        productsGrid.DataSource = null;
        productsGrid.DataSource = products;

        SetColumn("Id", "No.", fillWeight: 30);
        SetColumn("Name", "Product", fillWeight: 160);
        SetColumn("Category", "Category");
        SetColumn("PriceXaf", "Price (FCFA)", format: "N0");
        SetColumn("Stock", "Stock", fillWeight: 60);
        SetColumn("StockValueXaf", "Stock value (FCFA)", format: "N0");
        SetColumn("IsLowStock", "Low", visible: false);

        int total = products.Sum(p => p.StockValueXaf);
        SetStatus($"{products.Count} products, stock value {Money.Format(total)}");
    }

    private void SetColumn(string property, string header, string? format = null,
                           int fillWeight = 100, bool visible = true)
    {
        DataGridViewColumn? column = productsGrid.Columns[property];
        if (column == null)
            return;

        column.HeaderText = header;
        column.FillWeight = fillWeight;
        column.Visible = visible;
        if (format != null)
        {
            column.DefaultCellStyle.Format = format;
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }

    /// <summary>The product in the selected row, or null if nothing is selected.</summary>
    private Product? SelectedProduct() => productsGrid.CurrentRow?.DataBoundItem as Product;

    private void productsGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        // Paint low-stock rows pink
        if (e.CellStyle != null &&
            e.RowIndex >= 0 &&
            productsGrid.Rows[e.RowIndex].DataBoundItem is Product p &&
            p.IsLowStock)
        {
            e.CellStyle.BackColor = Color.MistyRose;
        }
    }

    private void productsGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            EditSelectedProduct();
    }

    private void searchTextBox_TextChanged(object sender, EventArgs e) => ShowProducts();

    // =====================================================================
    // Products menu
    // =====================================================================

    // WORKED EXAMPLE: open a dialog, then save what it returns.
    private void newProductMenuItem_Click(object sender, EventArgs e)
    {
        using var form = new ProductForm();
        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            _repo.AddProduct(form.Product);
            ShowProducts();
            SetStatus($"Added {form.Product.Name}");
        }
        catch (InvalidOperationException ex)
        {
            ShowError(ex.Message);
        }
    }

    private void editProductMenuItem_Click(object sender, EventArgs e) => EditSelectedProduct();

    // WORKED EXAMPLE: the same dialog, filled with an existing product.
    private void EditSelectedProduct()
    {
        if (SelectedProduct() is not Product product)
        {
            ShowError("Select a product first.");
            return;
        }

        using var form = new ProductForm(product);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            _repo.UpdateProduct(form.Product);
            SetStatus($"Saved {form.Product.Name}");
        }
        catch (InvalidOperationException ex)
        {
            ShowError(ex.Message);
        }
        ShowProducts();   // reload from the database either way
    }

    private void deleteProductMenuItem_Click(object sender, EventArgs e)
    {
        // TODO S1: delete the selected product.
        //   1. Get it with SelectedProduct(). If null, ShowError("Select a product first.") and return.
        //   2. Ask "Delete ...?" with MessageBox.Show(..., MessageBoxButtons.YesNo). Stop unless Yes.
        //   3. Call _repo.DeleteProduct(product.Id), then ShowProducts().
        //   4. Catch InvalidOperationException (a product with sales can't be deleted) and ShowError.
        NotBuiltYet("S1");
    }

    private void sellMenuItem_Click(object sender, EventArgs e)
    {
        // TODO S3: sell the selected product.
        //   1. Get the selected product (see EditSelectedProduct for the pattern).
        //   2. Open: using var form = new QuantityForm(product, "Sell");
        //   3. If ShowDialog returns OK, call _repo.Sell(product.Id, form.Quantity).
        //   4. ShowProducts(), and SetStatus with what was sold and the total.
        //   5. Catch InvalidOperationException (not enough stock) and ShowError.
        NotBuiltYet("S3");
    }

    private void restockMenuItem_Click(object sender, EventArgs e)
    {
        // TODO M1 (Monday): finish Restock in ShopRepository first. Then copy your Sell code here and change two things:
        //   open new QuantityForm(product, "Restock")  and call  _repo.Restock(product.Id, form.Quantity);
        NotBuiltYet("M1");
    }

    // =====================================================================
    // Reports menu
    // =====================================================================

    private void lowStockMenuItem_Click(object sender, EventArgs e)
    {
        // TODO S4: show the low-stock products in a MessageBox, one per line, like "Palm oil 1L: 4 left".
        //   _repo.LowStockProducts() gives the list.
        //   string.Join(Environment.NewLine, list.Select(p => ...)) joins the lines.
        //   If the list is empty, show "No products are low on stock."
        NotBuiltYet("S4");
    }

    private void todaySalesMenuItem_Click(object sender, EventArgs e)
    {
        // TODO S5: show today's sales total in a MessageBox.
        //   _repo.SalesTotalFor(DateTime.Today) and Money.Format(...)
        NotBuiltYet("S5");
    }

    private void salesByDayMenuItem_Click(object sender, EventArgs e)
    {
        using var form = new SalesReportForm(_repo);
        form.ShowDialog(this);
    }

    private void bestSellersMenuItem_Click(object sender, EventArgs e)
    {
        // EXTRA M2 (optional): after writing BestSellers in ShopRepository,
        //   show _repo.BestSellers() in a MessageBox, one line each (like the low stock report).
        NotBuiltYet("M2 (optional)");
    }

    // =====================================================================
    // File menu
    // =====================================================================

    private void exitMenuItem_Click(object sender, EventArgs e) => Close();

    // =====================================================================
    // Events from the repository
    // =====================================================================

    private void Repo_LowStock(object? sender, LowStockEventArgs e)
    {
        MessageBox.Show(
            $"{e.Product.Name} has only {e.Product.Stock} left. Time to reorder.",
            "Low stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    // =====================================================================
    // Small helpers
    // =====================================================================

    private void SetStatus(string text) => statusLabel.Text = text;

    private static void ShowError(string message) =>
        MessageBox.Show(message, ShopSettings.ShopName, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private static void NotBuiltYet(string todo) =>
        MessageBox.Show($"This feature is not built yet. It is TODO {todo}.", ShopSettings.ShopName);
}
