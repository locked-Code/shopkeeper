using ShopKeeper.Core;

namespace ShopKeeper.Desktop;

/// <summary>Shows every sale of one day, with the day's total.</summary>
public partial class SalesReportForm : Form
{
    private readonly ShopRepository _repo;

    public SalesReportForm(ShopRepository repo)
    {
        _repo = repo;
        InitializeComponent();
    }

    private void SalesReportForm_Load(object sender, EventArgs e) => ShowSales();

    private void dayPicker_ValueChanged(object sender, EventArgs e) => ShowSales();

    private void ShowSales()
    {
        List<Sale> sales = _repo.GetSales(dayPicker.Value);

        salesGrid.DataSource = null;
        salesGrid.DataSource = sales;

        HideColumn("Id");
        HideColumn("ProductId");
        FormatColumn("SoldAt", "Time", "HH:mm");
        FormatColumn("ProductName", "Product", null);
        FormatColumn("UnitPriceXaf", "Unit price (FCFA)", "N0");
        FormatColumn("TotalXaf", "Total (FCFA)", "N0");

        totalLabel.Text = $"{sales.Count} sales, total {Money.Format(sales.Sum(s => s.TotalXaf))}";
    }

    private void HideColumn(string property)
    {
        DataGridViewColumn? column = salesGrid.Columns[property];
        if (column != null)
            column.Visible = false;
    }

    private void FormatColumn(string property, string header, string? format)
    {
        DataGridViewColumn? column = salesGrid.Columns[property];
        if (column == null)
            return;
        column.HeaderText = header;
        if (format != null)
            column.DefaultCellStyle.Format = format;
    }
}
