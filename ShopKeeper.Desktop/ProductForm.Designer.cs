namespace ShopKeeper.Desktop;

partial class ProductForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        nameLabel = new Label();
        nameTextBox = new TextBox();
        categoryLabel = new Label();
        categoryComboBox = new ComboBox();
        priceLabel = new Label();
        priceNumericUpDown = new NumericUpDown();
        stockLabel = new Label();
        stockNumericUpDown = new NumericUpDown();
        saveButton = new Button();
        cancelButton = new Button();
        errorProvider = new ErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)priceNumericUpDown).BeginInit();
        ((System.ComponentModel.ISupportInitialize)stockNumericUpDown).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        //
        // nameLabel
        //
        nameLabel.AutoSize = true;
        nameLabel.Location = new Point(16, 19);
        nameLabel.Name = "nameLabel";
        nameLabel.Size = new Size(49, 20);
        nameLabel.TabIndex = 0;
        nameLabel.Text = "Name";
        //
        // nameTextBox
        //
        nameTextBox.Location = new Point(130, 16);
        nameTextBox.Name = "nameTextBox";
        nameTextBox.Size = new Size(240, 27);
        nameTextBox.TabIndex = 1;
        //
        // categoryLabel
        //
        categoryLabel.AutoSize = true;
        categoryLabel.Location = new Point(16, 56);
        categoryLabel.Name = "categoryLabel";
        categoryLabel.Size = new Size(69, 20);
        categoryLabel.TabIndex = 2;
        categoryLabel.Text = "Category";
        //
        // categoryComboBox
        //
        categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        categoryComboBox.FormattingEnabled = true;
        categoryComboBox.Location = new Point(130, 53);
        categoryComboBox.Name = "categoryComboBox";
        categoryComboBox.Size = new Size(240, 28);
        categoryComboBox.TabIndex = 3;
        //
        // priceLabel
        //
        priceLabel.AutoSize = true;
        priceLabel.Location = new Point(16, 94);
        priceLabel.Name = "priceLabel";
        priceLabel.Size = new Size(91, 20);
        priceLabel.TabIndex = 4;
        priceLabel.Text = "Price (FCFA)";
        //
        // priceNumericUpDown
        //
        priceNumericUpDown.Location = new Point(130, 92);
        priceNumericUpDown.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
        priceNumericUpDown.Name = "priceNumericUpDown";
        priceNumericUpDown.Size = new Size(150, 27);
        priceNumericUpDown.TabIndex = 5;
        priceNumericUpDown.ThousandsSeparator = true;
        //
        // stockLabel
        //
        stockLabel.AutoSize = true;
        stockLabel.Location = new Point(16, 132);
        stockLabel.Name = "stockLabel";
        stockLabel.Size = new Size(45, 20);
        stockLabel.TabIndex = 6;
        stockLabel.Text = "Stock";
        //
        // stockNumericUpDown
        //
        stockNumericUpDown.Location = new Point(130, 130);
        stockNumericUpDown.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        stockNumericUpDown.Name = "stockNumericUpDown";
        stockNumericUpDown.Size = new Size(150, 27);
        stockNumericUpDown.TabIndex = 7;
        stockNumericUpDown.ThousandsSeparator = true;
        //
        // saveButton
        //
        saveButton.Location = new Point(180, 180);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(90, 34);
        saveButton.TabIndex = 8;
        saveButton.Text = "Save";
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += saveButton_Click;
        //
        // cancelButton
        //
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(280, 180);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(90, 34);
        cancelButton.TabIndex = 9;
        cancelButton.Text = "Cancel";
        cancelButton.UseVisualStyleBackColor = true;
        //
        // errorProvider
        //
        errorProvider.ContainerControl = this;
        //
        // ProductForm
        //
        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(400, 232);
        Controls.Add(cancelButton);
        Controls.Add(saveButton);
        Controls.Add(stockNumericUpDown);
        Controls.Add(stockLabel);
        Controls.Add(priceNumericUpDown);
        Controls.Add(priceLabel);
        Controls.Add(categoryComboBox);
        Controls.Add(categoryLabel);
        Controls.Add(nameTextBox);
        Controls.Add(nameLabel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ProductForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Product";
        ((System.ComponentModel.ISupportInitialize)priceNumericUpDown).EndInit();
        ((System.ComponentModel.ISupportInitialize)stockNumericUpDown).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label nameLabel;
    private TextBox nameTextBox;
    private Label categoryLabel;
    private ComboBox categoryComboBox;
    private Label priceLabel;
    private NumericUpDown priceNumericUpDown;
    private Label stockLabel;
    private NumericUpDown stockNumericUpDown;
    private Button saveButton;
    private Button cancelButton;
    private ErrorProvider errorProvider;
}
