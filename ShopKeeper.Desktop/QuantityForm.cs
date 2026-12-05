using ShopKeeper.Core;

namespace ShopKeeper.Desktop;

/// <summary>
/// A small dialog that asks "how many?" for one product.
/// Used for selling:    new QuantityForm(product, "Sell")
/// and for restocking:  new QuantityForm(product, "Restock")
/// The OK button's DialogResult is OK (set in the designer), so clicking it closes the form.
/// </summary>
public partial class QuantityForm : Form
{
    private readonly Product _product;

    public int Quantity => (int)quantityNumericUpDown.Value;

    public QuantityForm(Product product, string action)
    {
        _product = product;
        InitializeComponent();

        Text = $"{action} {product.Name}";
        okButton.Text = action;
        productLabel.Text = $"{product.Name}: {Money.Format(product.PriceXaf)} each, {product.Stock} in stock";
        UpdateTotal();
    }

    private void quantityNumericUpDown_ValueChanged(object sender, EventArgs e) => UpdateTotal();

    private void UpdateTotal()
    {
        // TODO S2: show the total (price x quantity) in totalLabel, like "Total: 9,000 FCFA".
        //   This method runs when the form opens and every time the quantity changes.
    }
}
