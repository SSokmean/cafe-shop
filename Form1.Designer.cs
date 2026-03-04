namespace CafeShop;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.splitContainerMain = new System.Windows.Forms.SplitContainer();
        this.flowLayoutPanelProducts = new System.Windows.Forms.FlowLayoutPanel();
        this.dataGridViewCart = new System.Windows.Forms.DataGridView();
        this.panelCartBottom = new System.Windows.Forms.Panel();
        this.lblTotal = new System.Windows.Forms.Label();
        this.btnMorningCombo = new System.Windows.Forms.Button();
        this.btnEveningCombo = new System.Windows.Forms.Button();
        this.btnCustomDrink = new System.Windows.Forms.Button();
        this.btnDuplicateItem = new System.Windows.Forms.Button();
        this.btnRemoveItem = new System.Windows.Forms.Button();
        this.btnAdmin = new System.Windows.Forms.Button();
        this.lblCartTitle = new System.Windows.Forms.Label();
        this.panelTop = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.btnPrintInvoice = new System.Windows.Forms.Button();

        ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
        this.splitContainerMain.Panel1.SuspendLayout();
        this.splitContainerMain.Panel2.SuspendLayout();
        this.splitContainerMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCart)).BeginInit();
        this.panelCartBottom.SuspendLayout();
        this.panelTop.SuspendLayout();
        this.SuspendLayout();

        // 
        // splitContainerMain
        // 
        this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splitContainerMain.Location = new System.Drawing.Point(0, 70);
        this.splitContainerMain.Name = "splitContainerMain";
        // 
        // splitContainerMain.Panel1
        // 
        this.splitContainerMain.Panel1.Controls.Add(this.flowLayoutPanelProducts);
        // 
        // splitContainerMain.Panel2
        // 
        this.splitContainerMain.Panel2.Controls.Add(this.dataGridViewCart);
        this.splitContainerMain.Panel2.Controls.Add(this.lblCartTitle);
        this.splitContainerMain.Panel2.Controls.Add(this.panelCartBottom);
        this.splitContainerMain.Size = new System.Drawing.Size(1200, 630);
        this.splitContainerMain.SplitterDistance = 750;
        this.splitContainerMain.TabIndex = 0;

        // 
        // flowLayoutPanelProducts
        // 
        this.flowLayoutPanelProducts.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flowLayoutPanelProducts.AutoScroll = true;
        this.flowLayoutPanelProducts.Padding = new System.Windows.Forms.Padding(10);
        this.flowLayoutPanelProducts.BackColor = System.Drawing.Color.White;
        this.flowLayoutPanelProducts.Name = "flowLayoutPanelProducts";

        // 
        // dataGridViewCart
        // 
        this.dataGridViewCart.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dataGridViewCart.AllowUserToAddRows = false;
        this.dataGridViewCart.AllowUserToDeleteRows = false;
        this.dataGridViewCart.ReadOnly = true;
        this.dataGridViewCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dataGridViewCart.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dataGridViewCart.BackgroundColor = System.Drawing.Color.WhiteSmoke;
        this.dataGridViewCart.RowHeadersVisible = false;
        this.dataGridViewCart.AllowUserToResizeRows = false;
        this.dataGridViewCart.Name = "dataGridViewCart";

        // 
        // lblCartTitle
        // 
        this.lblCartTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblCartTitle.Height = 40;
        this.lblCartTitle.Text = "Shopping Cart";
        this.lblCartTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        this.lblCartTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.lblCartTitle.BackColor = System.Drawing.Color.LightGray;

        // 
        // panelCartBottom
        // 
        this.panelCartBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.panelCartBottom.Height = 220;
        this.panelCartBottom.BackColor = System.Drawing.Color.White;
        this.panelCartBottom.Name = "panelCartBottom";
        this.panelCartBottom.Padding = new System.Windows.Forms.Padding(10);
        
        // Add Controls to PanelCartBottom
        this.panelCartBottom.Controls.Add(this.lblTotal);
        this.panelCartBottom.Controls.Add(this.btnMorningCombo);
        this.panelCartBottom.Controls.Add(this.btnEveningCombo);
        this.panelCartBottom.Controls.Add(this.btnCustomDrink);
        this.panelCartBottom.Controls.Add(this.btnDuplicateItem);
        this.panelCartBottom.Controls.Add(this.btnRemoveItem);
        this.panelCartBottom.Controls.Add(this.btnPrintInvoice);

        // 
        // lblTotal
        // 
        this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.lblTotal.Location = new System.Drawing.Point(0, 10);
        this.lblTotal.Width = 430;
        this.lblTotal.Height = 40;
        this.lblTotal.Text = "Total: $0.00";
        this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this.lblTotal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Left;

        // 
        // btnDuplicateItem
        // 
        this.btnDuplicateItem.Location = new System.Drawing.Point(15, 60);
        this.btnDuplicateItem.Size = new System.Drawing.Size(130, 40);
        this.btnDuplicateItem.Text = "Duplicate Item";
        this.btnDuplicateItem.UseVisualStyleBackColor = true;
        this.btnDuplicateItem.Click += new System.EventHandler(this.btnDuplicateItem_Click);

        // 
        // btnRemoveItem
        // 
        this.btnRemoveItem.Location = new System.Drawing.Point(155, 60);
        this.btnRemoveItem.Size = new System.Drawing.Size(130, 40);
        this.btnRemoveItem.Text = "Remove Item";
        this.btnRemoveItem.UseVisualStyleBackColor = true;
        this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);

        // 
        // btnPrintInvoice
        // 
        this.btnPrintInvoice.Location = new System.Drawing.Point(300, 60);
        this.btnPrintInvoice.Size = new System.Drawing.Size(130, 40);
        this.btnPrintInvoice.Text = "Print Invoice";
        this.btnPrintInvoice.BackColor = System.Drawing.Color.MediumSeaGreen;
        this.btnPrintInvoice.ForeColor = System.Drawing.Color.White;
        this.btnPrintInvoice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnPrintInvoice.Click += new System.EventHandler(this.btnPrintInvoice_Click);

        // 
        // btnMorningCombo
        // 
        this.btnMorningCombo.Location = new System.Drawing.Point(15, 110);
        this.btnMorningCombo.Size = new System.Drawing.Size(270, 40);
        this.btnMorningCombo.Text = "+ Add Morning Combo";
        this.btnMorningCombo.BackColor = System.Drawing.Color.LightYellow;
        this.btnMorningCombo.Click += new System.EventHandler(this.btnMorningCombo_Click);

        // 
        // btnEveningCombo
        // 
        this.btnEveningCombo.Location = new System.Drawing.Point(15, 160);
        this.btnEveningCombo.Size = new System.Drawing.Size(270, 40);
        this.btnEveningCombo.Text = "+ Add Evening Combo";
        this.btnEveningCombo.BackColor = System.Drawing.Color.Lavender;
        this.btnEveningCombo.Click += new System.EventHandler(this.btnEveningCombo_Click);

        // 
        // btnCustomDrink
        // 
        this.btnCustomDrink.Location = new System.Drawing.Point(300, 110);
        this.btnCustomDrink.Size = new System.Drawing.Size(130, 90);
        this.btnCustomDrink.Text = "Build Custom Drink";
        this.btnCustomDrink.BackColor = System.Drawing.Color.LightBlue;
        this.btnCustomDrink.Click += new System.EventHandler(this.btnCustomDrink_Click);

        // 
        // panelTop
        // 
        this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelTop.Height = 70;
        this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
        this.panelTop.Controls.Add(this.lblTitle);
        this.panelTop.Controls.Add(this.btnAdmin);
        this.panelTop.Name = "panelTop";

        // 
        // lblTitle
        // 
        this.lblTitle.Dock = System.Windows.Forms.DockStyle.Left;
        this.lblTitle.Width = 300;
        this.lblTitle.Text = "CAFE RUPP";
        this.lblTitle.ForeColor = System.Drawing.Color.White;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblTitle.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);

        // 
        // btnAdmin
        // 
        this.btnAdmin.Dock = System.Windows.Forms.DockStyle.Right;
        this.btnAdmin.Width = 150;
        this.btnAdmin.Text = "Manage Stock";
        this.btnAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAdmin.ForeColor = System.Drawing.Color.White;
        this.btnAdmin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnAdmin.Click += new System.EventHandler(this.btnAdmin_Click);

        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1200, 700);
        this.Controls.Add(this.splitContainerMain);
        this.Controls.Add(this.panelTop);
        this.Name = "Form1";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Cafe Rupp Point of Sale";
        this.Load += new System.EventHandler(this.Form1_Load);
        
        this.splitContainerMain.Panel1.ResumeLayout(false);
        this.splitContainerMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
        this.splitContainerMain.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dataGridViewCart)).EndInit();
        this.panelCartBottom.ResumeLayout(false);
        this.panelTop.ResumeLayout(false);
        this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.SplitContainer splitContainerMain;
    private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelProducts;
    private System.Windows.Forms.Panel panelTop;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Button btnAdmin;
    private System.Windows.Forms.DataGridView dataGridViewCart;
    private System.Windows.Forms.Label lblCartTitle;
    private System.Windows.Forms.Panel panelCartBottom;
    private System.Windows.Forms.Label lblTotal;
    private System.Windows.Forms.Button btnMorningCombo;
    private System.Windows.Forms.Button btnEveningCombo;
    private System.Windows.Forms.Button btnCustomDrink;
    private System.Windows.Forms.Button btnDuplicateItem;
    private System.Windows.Forms.Button btnRemoveItem;
    private System.Windows.Forms.Button btnPrintInvoice;
}
