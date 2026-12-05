namespace ShopKeeper.Desktop;

partial class SalesReportForm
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
        dayLabel = new Label();
        dayPicker = new DateTimePicker();
        salesGrid = new DataGridView();
        totalLabel = new Label();
        ((System.ComponentModel.ISupportInitialize)salesGrid).BeginInit();
        SuspendLayout();
        //
        // dayLabel
        //
        dayLabel.AutoSize = true;
        dayLabel.Location = new Point(16, 19);
        dayLabel.Name = "dayLabel";
        dayLabel.Size = new Size(33, 20);
        dayLabel.TabIndex = 0;
        dayLabel.Text = "Day";
        //
        // dayPicker
        //
        dayPicker.Location = new Point(64, 15);
        dayPicker.Name = "dayPicker";
        dayPicker.Size = new Size(280, 27);
        dayPicker.TabIndex = 1;
        dayPicker.ValueChanged += dayPicker_ValueChanged;
        //
        // salesGrid
        //
        salesGrid.AllowUserToAddRows = false;
        salesGrid.AllowUserToDeleteRows = false;
        salesGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        salesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        salesGrid.BackgroundColor = SystemColors.Window;
        salesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        salesGrid.Location = new Point(16, 56);
        salesGrid.MultiSelect = false;
        salesGrid.Name = "salesGrid";
        salesGrid.ReadOnly = true;
        salesGrid.RowHeadersVisible = false;
        salesGrid.RowHeadersWidth = 51;
        salesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        salesGrid.Size = new Size(648, 330);
        salesGrid.TabIndex = 2;
        //
        // totalLabel
        //
        totalLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        totalLabel.AutoSize = true;
        totalLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        totalLabel.Location = new Point(16, 398);
        totalLabel.Name = "totalLabel";
        totalLabel.Size = new Size(60, 25);
        totalLabel.TabIndex = 3;
        totalLabel.Text = "Total:";
        //
        // SalesReportForm
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(680, 440);
        Controls.Add(totalLabel);
        Controls.Add(salesGrid);
        Controls.Add(dayPicker);
        Controls.Add(dayLabel);
        MinimizeBox = false;
        MinimumSize = new Size(500, 350);
        Name = "SalesReportForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Sales by day";
        Load += SalesReportForm_Load;
        ((System.ComponentModel.ISupportInitialize)salesGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label dayLabel;
    private DateTimePicker dayPicker;
    private DataGridView salesGrid;
    private Label totalLabel;
}
