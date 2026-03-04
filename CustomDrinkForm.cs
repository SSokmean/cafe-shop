using System;
using System.Windows.Forms;
using CafeShop.Models;
using CafeShop.Patterns.Builder;

namespace CafeShop
{
    public partial class CustomDrinkForm : Form
    {
        public Drink CreatedDrink { get; private set; }

        public CustomDrinkForm()
        {
            InitializeComponent();
        }

        private void tkbSugar_Scroll(object sender, EventArgs e)
        {
            lblSugarValue.Text = $"{tkbSugar.Value}%";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaseDrink.Text))
            {
                MessageBox.Show("Please enter a base drink name.");
                return;
            }

            // Determine an arbitrary base price or fetch from DB. 
            // For custom builder, we'll start at a base $3.00.
            decimal basePrice = 3.00m;

            var builder = new DrinkBuilder(txtBaseDrink.Text.Trim(), basePrice);

            builder.SetSize(cmbSize.SelectedItem.ToString())
                   .SetTemperature(cmbTemp.SelectedItem.ToString())
                   .SetMilkType(cmbMilk.SelectedItem.ToString())
                   .SetSugarLevel(tkbSugar.Value);

            CreatedDrink = builder.Build();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
