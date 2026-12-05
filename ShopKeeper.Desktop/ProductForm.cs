using ShopKeeper.Core;

namespace ShopKeeper.Desktop;

/// <summary>
/// WORKED EXAMPLE of a dialog. The same form is used for New and for Edit:
///   new ProductForm()          -> empty form, creates a new Product
///   new ProductForm(product)   -> filled form, changes that product
/// The caller reads the result from the Product property after ShowDialog() returns OK.
/// </summary>
public partial class ProductForm : Form
{
    public Product Product { get; }

    public ProductForm(Product? product = null)
    {
        InitializeComponent();
        categoryComboBox.Items.AddRange(ShopSettings.Categories);

        if (product == null)
        {
            Product = new Product();
            Text = "New product";
            categoryComboBox.SelectedIndex = 0;
        }
        else
        {
            Product = product;
            Text = $"Edit {product.Name}";
            nameTextBox.Text = product.Name;
            if (!categoryComboBox.Items.Contains(product.Category))
                categoryComboBox.Items.Add(product.Category);
            categoryComboBox.SelectedItem = product.Category;
            priceNumericUpDown.Value = product.PriceXaf;
            stockNumericUpDown.Value = product.Stock;
        }
    }

    private void saveButton_Click(object sender, EventArgs e)
    {
        errorProvider.Clear();

        // Friendly checks for the user. Product checks again, so bad data can never get in.
        if (string.IsNullOrWhiteSpace(nameTextBox.Text))
        {
            errorProvider.SetError(nameTextBox, "Name is required.");
            nameTextBox.Focus();
            return;
        }
        if (priceNumericUpDown.Value == 0)
        {
            errorProvider.SetError(priceNumericUpDown, "Price must be more than 0.");
            priceNumericUpDown.Focus();
            return;
        }

        Product.Name = nameTextBox.Text;
        Product.Category = categoryComboBox.Text;
        Product.PriceXaf = (int)priceNumericUpDown.Value;
        Product.Stock = (int)stockNumericUpDown.Value;

        DialogResult = DialogResult.OK;   // closes the dialog and returns OK
    }
}
