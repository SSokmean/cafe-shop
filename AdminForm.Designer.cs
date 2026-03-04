namespace CafeShop;

partial class AdminForm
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

    private void InitializeComponent()
    {
        this.dataGridViewProducts = new System.Windows.Forms.DataGridView();
        this.panelEditor = new System.Windows.Forms.Panel();
        this.lblId = new System.Windows.Forms.Label();
        this.txtId = new System.Windows.Forms.TextBox();
        this.lblName = new System.Windows.Forms.Label();
        this.txtName = new System.Windows.Forms.TextBox();
        this.lblPrice = new System.Windows.Forms.Label();
        this.txtPrice = new System.Windows.Forms.TextBox();
        this.lblCategory = new System.Windows.Forms.Label();
        this.cmbCategory = new System.Windows.Forms.ComboBox();
        this.lblImage = new System.Windows.Forms.Label();
        this.txtImage = new System.Windows.Forms.TextBox();
        this.btnAdd = new System.Windows.Forms.Button();
        this.btnUpdate = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.btnClear = new System.Windows.Forms.Button();

        ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProducts)).BeginInit();
        this.panelEditor.SuspendLayout();
        this.SuspendLayout();

        // dataGridViewProducts
        this.dataGridViewProducts.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dataGridViewProducts.AllowUserToAddRows = false;
        this.dataGridViewProducts.AllowUserToDeleteRows = false;
        this.dataGridViewProducts.ReadOnly = true;
        this.dataGridViewProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dataGridViewProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dataGridViewProducts.MultiSelect = false;
        this.dataGridViewProducts.SelectionChanged += new System.EventHandler(this.dataGridViewProducts_SelectionChanged);

        // panelEditor
        this.panelEditor.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.panelEditor.Height = 150;
        this.panelEditor.Padding = new System.Windows.Forms.Padding(10);
        this.panelEditor.BackColor = System.Drawing.Color.WhiteSmoke;
        
        // Add controls to panelEditor
        this.panelEditor.Controls.Add(this.lblId);
        this.panelEditor.Controls.Add(this.txtId);
        this.panelEditor.Controls.Add(this.lblName);
        this.panelEditor.Controls.Add(this.txtName);
        this.panelEditor.Controls.Add(this.lblPrice);
        this.panelEditor.Controls.Add(this.txtPrice);
        this.panelEditor.Controls.Add(this.lblCategory);
        this.panelEditor.Controls.Add(this.cmbCategory);
        this.panelEditor.Controls.Add(this.lblImage);
        this.panelEditor.Controls.Add(this.txtImage);
        this.panelEditor.Controls.Add(this.btnAdd);
        this.panelEditor.Controls.Add(this.btnUpdate);
        this.panelEditor.Controls.Add(this.btnDelete);
        this.panelEditor.Controls.Add(this.btnClear);

        // Editor layout configuration
        this.lblId.Location = new System.Drawing.Point(20, 20);
        this.lblId.Size = new System.Drawing.Size(50, 25);
        this.lblId.Text = "ID:";
        
        this.txtId.Location = new System.Drawing.Point(80, 20);
        this.txtId.Size = new System.Drawing.Size(50, 25);
        this.txtId.ReadOnly = true;
        this.txtId.BackColor = System.Drawing.Color.LightGray;

        this.lblName.Location = new System.Drawing.Point(150, 20);
        this.lblName.Size = new System.Drawing.Size(50, 25);
        this.lblName.Text = "Name:";

        this.txtName.Location = new System.Drawing.Point(200, 20);
        this.txtName.Size = new System.Drawing.Size(150, 25);

        this.lblPrice.Location = new System.Drawing.Point(370, 20);
        this.lblPrice.Size = new System.Drawing.Size(50, 25);
        this.lblPrice.Text = "Price:";

        this.txtPrice.Location = new System.Drawing.Point(420, 20);
        this.txtPrice.Size = new System.Drawing.Size(100, 25);

        this.lblCategory.Location = new System.Drawing.Point(20, 60);
        this.lblCategory.Size = new System.Drawing.Size(60, 25);
        this.lblCategory.Text = "Category:";

        this.cmbCategory.Location = new System.Drawing.Point(80, 60);
        this.cmbCategory.Size = new System.Drawing.Size(100, 25);
        this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbCategory.Items.AddRange(new object[] { "Drink", "Food" });
        this.cmbCategory.SelectedIndex = 0;

        this.lblImage.Location = new System.Drawing.Point(200, 60);
        this.lblImage.Size = new System.Drawing.Size(80, 25);
        this.lblImage.Text = "Image Path:";

        this.txtImage.Location = new System.Drawing.Point(280, 60);
        this.txtImage.Size = new System.Drawing.Size(240, 25);

        this.btnAdd.Location = new System.Drawing.Point(550, 20);
        this.btnAdd.Size = new System.Drawing.Size(80, 30);
        this.btnAdd.Text = "Add";
        this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

        this.btnUpdate.Location = new System.Drawing.Point(640, 20);
        this.btnUpdate.Size = new System.Drawing.Size(80, 30);
        this.btnUpdate.Text = "Update";
        this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

        this.btnDelete.Location = new System.Drawing.Point(550, 60);
        this.btnDelete.Size = new System.Drawing.Size(80, 30);
        this.btnDelete.Text = "Delete";
        this.btnDelete.ForeColor = System.Drawing.Color.Red;
        this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

        this.btnClear.Location = new System.Drawing.Point(640, 60);
        this.btnClear.Size = new System.Drawing.Size(80, 30);
        this.btnClear.Text = "Clear";
        this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

        // Form settings
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 450);
        this.Controls.Add(this.dataGridViewProducts);
        this.Controls.Add(this.panelEditor);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Manage Stock";
        this.Load += new System.EventHandler(this.AdminForm_Load);

        ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProducts)).EndInit();
        this.panelEditor.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.DataGridView dataGridViewProducts;
    private System.Windows.Forms.Panel panelEditor;
    private System.Windows.Forms.Label lblId;
    private System.Windows.Forms.TextBox txtId;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.Label lblPrice;
    private System.Windows.Forms.TextBox txtPrice;
    private System.Windows.Forms.Label lblCategory;
    private System.Windows.Forms.ComboBox cmbCategory;
    private System.Windows.Forms.Label lblImage;
    private System.Windows.Forms.TextBox txtImage;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnUpdate;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnClear;
}
