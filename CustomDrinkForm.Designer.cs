namespace CafeShop;

partial class CustomDrinkForm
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
        this.lblBaseDrink = new System.Windows.Forms.Label();
        this.txtBaseDrink = new System.Windows.Forms.TextBox();
        this.lblSize = new System.Windows.Forms.Label();
        this.cmbSize = new System.Windows.Forms.ComboBox();
        this.lblTemp = new System.Windows.Forms.Label();
        this.cmbTemp = new System.Windows.Forms.ComboBox();
        this.lblMilk = new System.Windows.Forms.Label();
        this.cmbMilk = new System.Windows.Forms.ComboBox();
        this.lblSugar = new System.Windows.Forms.Label();
        this.tkbSugar = new System.Windows.Forms.TrackBar();
        this.lblSugarValue = new System.Windows.Forms.Label();
        this.btnAdd = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();

        ((System.ComponentModel.ISupportInitialize)(this.tkbSugar)).BeginInit();
        this.SuspendLayout();

        // lblBaseDrink
        this.lblBaseDrink.Location = new System.Drawing.Point(20, 20);
        this.lblBaseDrink.Size = new System.Drawing.Size(100, 25);
        this.lblBaseDrink.Text = "Base Drink:";

        // txtBaseDrink
        this.txtBaseDrink.Location = new System.Drawing.Point(130, 20);
        this.txtBaseDrink.Size = new System.Drawing.Size(200, 25);
        this.txtBaseDrink.Text = "Coffee";

        // lblSize
        this.lblSize.Location = new System.Drawing.Point(20, 60);
        this.lblSize.Size = new System.Drawing.Size(100, 25);
        this.lblSize.Text = "Size:";

        // cmbSize
        this.cmbSize.Location = new System.Drawing.Point(130, 60);
        this.cmbSize.Size = new System.Drawing.Size(200, 25);
        this.cmbSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbSize.Items.AddRange(new object[] { "Small", "Medium", "Large" });
        this.cmbSize.SelectedIndex = 1;

        // lblTemp
        this.lblTemp.Location = new System.Drawing.Point(20, 100);
        this.lblTemp.Size = new System.Drawing.Size(100, 25);
        this.lblTemp.Text = "Temperature:";

        // cmbTemp
        this.cmbTemp.Location = new System.Drawing.Point(130, 100);
        this.cmbTemp.Size = new System.Drawing.Size(200, 25);
        this.cmbTemp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbTemp.Items.AddRange(new object[] { "Hot", "Iced" });
        this.cmbTemp.SelectedIndex = 0;

        // lblMilk
        this.lblMilk.Location = new System.Drawing.Point(20, 140);
        this.lblMilk.Size = new System.Drawing.Size(100, 25);
        this.lblMilk.Text = "Milk Type:";

        // cmbMilk
        this.cmbMilk.Location = new System.Drawing.Point(130, 140);
        this.cmbMilk.Size = new System.Drawing.Size(200, 25);
        this.cmbMilk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbMilk.Items.AddRange(new object[] { "Regular", "Oat", "Almond" });
        this.cmbMilk.SelectedIndex = 0;

        // lblSugar
        this.lblSugar.Location = new System.Drawing.Point(20, 180);
        this.lblSugar.Size = new System.Drawing.Size(100, 25);
        this.lblSugar.Text = "Sugar Level:";

        // tkbSugar
        this.tkbSugar.Location = new System.Drawing.Point(120, 180);
        this.tkbSugar.Size = new System.Drawing.Size(180, 45);
        this.tkbSugar.LargeChange = 50;
        this.tkbSugar.SmallChange = 25;
        this.tkbSugar.Maximum = 150;
        this.tkbSugar.Minimum = 0;
        this.tkbSugar.TickFrequency = 25;
        this.tkbSugar.Value = 100;
        this.tkbSugar.Scroll += new System.EventHandler(this.tkbSugar_Scroll);

        // lblSugarValue
        this.lblSugarValue.Location = new System.Drawing.Point(310, 185);
        this.lblSugarValue.Size = new System.Drawing.Size(50, 25);
        this.lblSugarValue.Text = "100%";

        // btnAdd
        this.btnAdd.Location = new System.Drawing.Point(230, 240);
        this.btnAdd.Size = new System.Drawing.Size(100, 35);
        this.btnAdd.Text = "Add Drink";
        this.btnAdd.BackColor = System.Drawing.Color.LightGreen;
        this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

        // btnCancel
        this.btnCancel.Location = new System.Drawing.Point(120, 240);
        this.btnCancel.Size = new System.Drawing.Size(100, 35);
        this.btnCancel.Text = "Cancel";
        this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

        // Form settings
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(380, 300);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.btnAdd);
        this.Controls.Add(this.lblSugarValue);
        this.Controls.Add(this.tkbSugar);
        this.Controls.Add(this.lblSugar);
        this.Controls.Add(this.cmbMilk);
        this.Controls.Add(this.lblMilk);
        this.Controls.Add(this.cmbTemp);
        this.Controls.Add(this.lblTemp);
        this.Controls.Add(this.cmbSize);
        this.Controls.Add(this.lblSize);
        this.Controls.Add(this.txtBaseDrink);
        this.Controls.Add(this.lblBaseDrink);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Custom Drink Builder";

        ((System.ComponentModel.ISupportInitialize)(this.tkbSugar)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblBaseDrink;
    private System.Windows.Forms.TextBox txtBaseDrink;
    private System.Windows.Forms.Label lblSize;
    private System.Windows.Forms.ComboBox cmbSize;
    private System.Windows.Forms.Label lblTemp;
    private System.Windows.Forms.ComboBox cmbTemp;
    private System.Windows.Forms.Label lblMilk;
    private System.Windows.Forms.ComboBox cmbMilk;
    private System.Windows.Forms.Label lblSugar;
    private System.Windows.Forms.TrackBar tkbSugar;
    private System.Windows.Forms.Label lblSugarValue;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnCancel;
}
