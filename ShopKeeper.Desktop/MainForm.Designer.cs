namespace ShopKeeper.Desktop;

partial class MainForm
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
        menuStrip = new MenuStrip();
        fileMenu = new ToolStripMenuItem();
        exitMenuItem = new ToolStripMenuItem();
        productsMenu = new ToolStripMenuItem();
        newProductMenuItem = new ToolStripMenuItem();
        editProductMenuItem = new ToolStripMenuItem();
        sellMenuItem = new ToolStripMenuItem();
        restockMenuItem = new ToolStripMenuItem();
        productsSeparator = new ToolStripSeparator();
        deleteProductMenuItem = new ToolStripMenuItem();
        reportsMenu = new ToolStripMenuItem();
        lowStockMenuItem = new ToolStripMenuItem();
        todaySalesMenuItem = new ToolStripMenuItem();
        salesByDayMenuItem = new ToolStripMenuItem();
        bestSellersMenuItem = new ToolStripMenuItem();
        searchPanel = new Panel();
        searchTextBox = new TextBox();
        searchLabel = new Label();
        productsGrid = new DataGridView();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();
        menuStrip.SuspendLayout();
        searchPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)productsGrid).BeginInit();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // menuStrip
        //
        menuStrip.ImageScalingSize = new Size(20, 20);
        menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, productsMenu, reportsMenu });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(900, 28);
        menuStrip.TabIndex = 0;
        //
        // fileMenu
        //
        fileMenu.DropDownItems.AddRange(new ToolStripItem[] { exitMenuItem });
        fileMenu.Name = "fileMenu";
        fileMenu.Size = new Size(46, 24);
        fileMenu.Text = "&File";
        //
        // exitMenuItem
        //
        exitMenuItem.Name = "exitMenuItem";
        exitMenuItem.Size = new Size(224, 26);
        exitMenuItem.Text = "E&xit";
        exitMenuItem.Click += exitMenuItem_Click;
        //
        // productsMenu
        //
        productsMenu.DropDownItems.AddRange(new ToolStripItem[] { newProductMenuItem, editProductMenuItem, sellMenuItem, restockMenuItem, productsSeparator, deleteProductMenuItem });
        productsMenu.Name = "productsMenu";
        productsMenu.Size = new Size(79, 24);
        productsMenu.Text = "&Products";
        //
        // newProductMenuItem
        //
        newProductMenuItem.Name = "newProductMenuItem";
        newProductMenuItem.ShortcutKeys = Keys.Control | Keys.N;
        newProductMenuItem.Size = new Size(224, 26);
        newProductMenuItem.Text = "&New...";
        newProductMenuItem.Click += newProductMenuItem_Click;
        //
        // editProductMenuItem
        //
        editProductMenuItem.Name = "editProductMenuItem";
        editProductMenuItem.ShortcutKeys = Keys.Control | Keys.E;
        editProductMenuItem.Size = new Size(224, 26);
        editProductMenuItem.Text = "&Edit...";
        editProductMenuItem.Click += editProductMenuItem_Click;
        //
        // sellMenuItem
        //
        sellMenuItem.Name = "sellMenuItem";
        sellMenuItem.ShortcutKeys = Keys.F2;
        sellMenuItem.Size = new Size(224, 26);
        sellMenuItem.Text = "&Sell...";
        sellMenuItem.Click += sellMenuItem_Click;
        //
        // restockMenuItem
        //
        restockMenuItem.Name = "restockMenuItem";
        restockMenuItem.ShortcutKeys = Keys.F3;
        restockMenuItem.Size = new Size(224, 26);
        restockMenuItem.Text = "&Restock...";
        restockMenuItem.Click += restockMenuItem_Click;
        //
        // productsSeparator
        //
        productsSeparator.Name = "productsSeparator";
        productsSeparator.Size = new Size(221, 6);
        //
        // deleteProductMenuItem
        //
        deleteProductMenuItem.Name = "deleteProductMenuItem";
        deleteProductMenuItem.Size = new Size(224, 26);
        deleteProductMenuItem.Text = "&Delete";
        deleteProductMenuItem.Click += deleteProductMenuItem_Click;
        //
        // reportsMenu
        //
        reportsMenu.DropDownItems.AddRange(new ToolStripItem[] { lowStockMenuItem, todaySalesMenuItem, salesByDayMenuItem, bestSellersMenuItem });
        reportsMenu.Name = "reportsMenu";
        reportsMenu.Size = new Size(74, 24);
        reportsMenu.Text = "&Reports";
        //
        // lowStockMenuItem
        //
        lowStockMenuItem.Name = "lowStockMenuItem";
        lowStockMenuItem.Size = new Size(224, 26);
        lowStockMenuItem.Text = "&Low stock";
        lowStockMenuItem.Click += lowStockMenuItem_Click;
        //
        // todaySalesMenuItem
        //
        todaySalesMenuItem.Name = "todaySalesMenuItem";
        todaySalesMenuItem.Size = new Size(224, 26);
        todaySalesMenuItem.Text = "&Today's sales";
        todaySalesMenuItem.Click += todaySalesMenuItem_Click;
        //
        // salesByDayMenuItem
        //
        salesByDayMenuItem.Name = "salesByDayMenuItem";
        salesByDayMenuItem.Size = new Size(224, 26);
        salesByDayMenuItem.Text = "Sales by &day...";
        salesByDayMenuItem.Click += salesByDayMenuItem_Click;
        //
        // bestSellersMenuItem
        //
        bestSellersMenuItem.Name = "bestSellersMenuItem";
        bestSellersMenuItem.Size = new Size(224, 26);
        bestSellersMenuItem.Text = "&Best sellers";
        bestSellersMenuItem.Click += bestSellersMenuItem_Click;
        //
        // searchPanel
        //
        searchPanel.Controls.Add(searchTextBox);
        searchPanel.Controls.Add(searchLabel);
        searchPanel.Dock = DockStyle.Top;
        searchPanel.Location = new Point(0, 28);
        searchPanel.Name = "searchPanel";
        searchPanel.Size = new Size(900, 48);
        searchPanel.TabIndex = 1;
        //
        // searchTextBox
        //
        searchTextBox.Location = new Point(80, 11);
        searchTextBox.Name = "searchTextBox";
        searchTextBox.PlaceholderText = "Type part of a product name";
        searchTextBox.Size = new Size(320, 27);
        searchTextBox.TabIndex = 1;
        searchTextBox.TextChanged += searchTextBox_TextChanged;
        //
        // searchLabel
        //
        searchLabel.AutoSize = true;
        searchLabel.Location = new Point(12, 14);
        searchLabel.Name = "searchLabel";
        searchLabel.Size = new Size(56, 20);
        searchLabel.TabIndex = 0;
        searchLabel.Text = "Search:";
        //
        // productsGrid
        //
        productsGrid.AllowUserToAddRows = false;
        productsGrid.AllowUserToDeleteRows = false;
        productsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        productsGrid.BackgroundColor = SystemColors.Window;
        productsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        productsGrid.Dock = DockStyle.Fill;
        productsGrid.Location = new Point(0, 76);
        productsGrid.MultiSelect = false;
        productsGrid.Name = "productsGrid";
        productsGrid.ReadOnly = true;
        productsGrid.RowHeadersVisible = false;
        productsGrid.RowHeadersWidth = 51;
        productsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        productsGrid.Size = new Size(900, 398);
        productsGrid.TabIndex = 2;
        productsGrid.CellDoubleClick += productsGrid_CellDoubleClick;
        productsGrid.CellFormatting += productsGrid_CellFormatting;
        //
        // statusStrip
        //
        statusStrip.ImageScalingSize = new Size(20, 20);
        statusStrip.Items.AddRange(new ToolStripItem[] { statusLabel });
        statusStrip.Location = new Point(0, 474);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(900, 26);
        statusStrip.TabIndex = 3;
        //
        // statusLabel
        //
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(50, 20);
        statusLabel.Text = "Ready";
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 500);
        Controls.Add(productsGrid);
        Controls.Add(searchPanel);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(700, 400);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ShopKeeper";
        Load += MainForm_Load;
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        searchPanel.ResumeLayout(false);
        searchPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)productsGrid).EndInit();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip;
    private ToolStripMenuItem fileMenu;
    private ToolStripMenuItem exitMenuItem;
    private ToolStripMenuItem productsMenu;
    private ToolStripMenuItem newProductMenuItem;
    private ToolStripMenuItem editProductMenuItem;
    private ToolStripMenuItem sellMenuItem;
    private ToolStripMenuItem restockMenuItem;
    private ToolStripSeparator productsSeparator;
    private ToolStripMenuItem deleteProductMenuItem;
    private ToolStripMenuItem reportsMenu;
    private ToolStripMenuItem lowStockMenuItem;
    private ToolStripMenuItem todaySalesMenuItem;
    private ToolStripMenuItem salesByDayMenuItem;
    private ToolStripMenuItem bestSellersMenuItem;
    private Panel searchPanel;
    private TextBox searchTextBox;
    private Label searchLabel;
    private DataGridView productsGrid;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;
}
