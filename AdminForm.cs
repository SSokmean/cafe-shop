using System;
using System.Windows.Forms;
using CafeShop.Database;
using CafeShop.Models;

namespace CafeShop
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            var products = DatabaseManager.Instance.GetAllProducts();
            dataGridViewProducts.DataSource = null; // reset
            dataGridViewProducts.DataSource = products;
        }

        private void dataGridViewProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewProducts.SelectedRows.Count > 0)
            {
                var row = dataGridViewProducts.SelectedRows[0];
                var product = row.DataBoundItem as IProduct;

                if (product != null)
                {
                    txtId.Text = product.Id.ToString();
                    txtName.Text = product.Name;
                    txtPrice.Text = product.Price.ToString("0.00");
                    cmbCategory.SelectedItem = product.Category;
                    txtImage.Text = product.ImagePath;
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtId.Text = "";
            txtName.Text = "";
            txtPrice.Text = "";
            cmbCategory.SelectedIndex = 0;
            txtImage.Text = "";
            dataGridViewProducts.ClearSelection();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInput(out decimal price))
            {
                IProduct newProduct;
                if (cmbCategory.SelectedItem.ToString() == "Drink")
                {
                    newProduct = new Drink();
                }
                else
                {
                    newProduct = new Food();
                }

                newProduct.Name = txtName.Text.Trim();
                newProduct.Price = price;
                newProduct.Category = cmbCategory.SelectedItem.ToString();
                newProduct.ImagePath = txtImage.Text.Trim();

                DatabaseManager.Instance.AddProduct(newProduct);
                LoadData();
                btnClear_Click(sender, e);
                MessageBox.Show("Product added successfully!");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Please select a product to update.");
                return;
            }

            if (ValidateInput(out decimal price))
            {
                IProduct updateProduct;
                if (cmbCategory.SelectedItem.ToString() == "Drink")
                {
                    updateProduct = new Drink();
                }
                else
                {
                    updateProduct = new Food();
                }
                
                updateProduct.Id = int.Parse(txtId.Text);
                updateProduct.Name = txtName.Text.Trim();
                updateProduct.Price = price;
                updateProduct.Category = cmbCategory.SelectedItem.ToString();
                updateProduct.ImagePath = txtImage.Text.Trim();

                DatabaseManager.Instance.UpdateProduct(updateProduct);
                LoadData();
                MessageBox.Show("Product updated successfully!");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Please select a product to delete.");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this product?", "Confirm Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = int.Parse(txtId.Text);
                DatabaseManager.Instance.DeleteProduct(id);
                LoadData();
                btnClear_Click(sender, e);
                MessageBox.Show("Product deleted successfully!");
            }
        }

        private bool ValidateInput(out decimal price)
        {
            price = 0;
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a name.");
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out price))
            {
                MessageBox.Show("Please enter a valid price.");
                return false;
            }

            return true;
        }
    }
}
