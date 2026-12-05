namespace ShopKeeper.Desktop;

partial class QuantityForm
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
        productLabel = new Label();
        quantityLabel = new Label();
        quantityNumericUpDown = new NumericUpDown();
        totalLabel = new Label();
        okButton = new Button();
        cancelButton = new Button();
        ((System.ComponentModel.ISupportInitialize)quantityNumericUpDown).BeginInit();
        SuspendLayout();
        //
        // productLabel
        //
        productLabel.AutoSize = true;
        productLabel.Location = new Point(16, 16);
        productLabel.Name = "productLabel";
        productLabel.Size = new Size(60, 20);
        productLabel.TabIndex = 0;
        productLabel.Text = "Product";
        //
        // quantityLabel
        //
        quantityLabel.AutoSize = true;
        quantityLabel.Location = new Point(16, 58);
        quantityLabel.Name = "quantityLabel";
        quantityLabel.Size = new Size(65, 20);
        quantityLabel.TabIndex = 1;
        quantityLabel.Text = "Quantity";
        //
        // quantityNumericUpDown
        //
        quantityNumericUpDown.Location = new Point(110, 56);
        quantityNumericUpDown.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
        quantityNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        quantityNumericUpDown.Name = "quantityNumericUpDown";
        quantityNumericUpDown.Size = new Size(120, 27);
        quantityNumericUpDown.TabIndex = 2;
        quantityNumericUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
        quantityNumericUpDown.ValueChanged += quantityNumericUpDown_ValueChanged;
        //
        // totalLabel
        //
        totalLabel.AutoSize = true;
        totalLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        totalLabel.Location = new Point(16, 100);
        totalLabel.Name = "totalLabel";
        totalLabel.Size = new Size(60, 25);
        totalLabel.TabIndex = 3;
        totalLabel.Text = "Total:";
        //
        // okButton
        //
        okButton.DialogResult = DialogResult.OK;
        okButton.Location = new Point(170, 146);
        okButton.Name = "okButton";
        okButton.Size = new Size(100, 34);
        okButton.TabIndex = 4;
        okButton.Text = "OK";
        okButton.UseVisualStyleBackColor = true;
        //
        // cancelButton
        //
        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(280, 146);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(100, 34);
        cancelButton.TabIndex = 5;
        cancelButton.Text = "Cancel";
        cancelButton.UseVisualStyleBackColor = true;
        //
        // QuantityForm
        //
        AcceptButton = okButton;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(400, 198);
        Controls.Add(cancelButton);
        Controls.Add(okButton);
        Controls.Add(totalLabel);
        Controls.Add(quantityNumericUpDown);
        Controls.Add(quantityLabel);
        Controls.Add(productLabel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "QuantityForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quantity";
        ((System.ComponentModel.ISupportInitialize)quantityNumericUpDown).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label productLabel;
    private Label quantityLabel;
    private NumericUpDown quantityNumericUpDown;
    private Label totalLabel;
    private Button okButton;
    private Button cancelButton;
}
