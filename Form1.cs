using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CafeShop.Database;
using CafeShop.Models;
using CafeShop.Patterns.AbstractFactory;
using CafeShop.Patterns.Prototype;
using System.Drawing.Printing;

namespace CafeShop
{
    public partial class Form1 : Form
    {
        private BindingList<CartItem> _cart = new BindingList<CartItem>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SetupCartGrid();
            LoadProductsFromDatabase();
            UpdateTotal();
        }

        private void SetupCartGrid()
        {
            dataGridViewCart.AutoGenerateColumns = false;
            
            dataGridViewCart.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Quantity", 
                HeaderText = "Qty", 
                Width = 50 
            });

            // We need a custom column to display the product name
            var nameColumn = new DataGridViewTextBoxColumn 
            { 
                HeaderText = "Item", 
                Name = "ItemName",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill 
            };
            dataGridViewCart.Columns.Add(nameColumn);

            var priceColumn = new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "TotalPrice", 
                HeaderText = "Price", 
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
            };
            dataGridViewCart.Columns.Add(priceColumn);

            // Bind data
            dataGridViewCart.DataSource = _cart;
            
            // Handle cell formatting to extract Product Name from the complex property
            dataGridViewCart.CellFormatting += DataGridViewCart_CellFormatting;
            
            // Listen for list changes to update total
            _cart.ListChanged += (s, args) => UpdateTotal();
        }

        private void DataGridViewCart_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridViewCart.Columns[e.ColumnIndex].Name == "ItemName" && e.RowIndex >= 0)
            {
                var item = _cart[e.RowIndex];
                if (item?.Product != null)
                {
                    e.Value = item.Product.Name;
                    e.FormattingApplied = true;
                }
            }
        }

        private void LoadProductsFromDatabase()
        {
            flowLayoutPanelProducts.Controls.Clear();
            var products = DatabaseManager.Instance.GetAllProducts();

            foreach (var product in products)
            {
                Panel productCard = new Panel
                {
                    Width = 150,
                    Height = 150,
                    Margin = new Padding(10),
                    BackColor = Color.WhiteSmoke,
                    BorderStyle = BorderStyle.FixedSingle,
                    Tag = product // Store product in tag
                };

                Label lblName = new Label
                {
                    Text = product.Name,
                    Dock = DockStyle.Top,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Height = 40
                };

                Label lblType = new Label
                {
                    Text = product.Category,
                    Dock = DockStyle.Top,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.Gray,
                    Height = 20
                };
                
                Label lblPrice = new Label
                {
                    Text = $"${product.Price:0.00}",
                    Dock = DockStyle.Bottom,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.Green,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    Height = 30
                };

                PictureBox pbImage = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.Transparent
                };

                if (!string.IsNullOrEmpty(product.ImagePath))
                {
                    // Look for image in the Images folder
                    string currentDir = System.IO.Directory.GetCurrentDirectory();
                    string possiblePath1 = System.IO.Path.Combine(currentDir, "Images", product.ImagePath);
                    string possiblePath2 = System.IO.Path.Combine(Application.StartupPath, "Images", product.ImagePath);
                    
                    if (System.IO.File.Exists(possiblePath1))
                    {
                        pbImage.ImageLocation = possiblePath1;
                    }
                    else if (System.IO.File.Exists(possiblePath2))
                    {
                        pbImage.ImageLocation = possiblePath2;
                    }
                }

                // Add click events to all parts of the card
                productCard.Click += DefaultProduct_Click;
                lblName.Click += (s, e) => DefaultProduct_Click(productCard, e);
                lblType.Click += (s, e) => DefaultProduct_Click(productCard, e);
                lblPrice.Click += (s, e) => DefaultProduct_Click(productCard, e);
                pbImage.Click += (s, e) => DefaultProduct_Click(productCard, e);

                productCard.Controls.Add(pbImage);
                productCard.Controls.Add(lblType);
                productCard.Controls.Add(lblName);
                productCard.Controls.Add(lblPrice);

                flowLayoutPanelProducts.Controls.Add(productCard);
            }
        }

        private void DefaultProduct_Click(object sender, EventArgs e)
        {
            var panel = sender as Panel;
            if (panel?.Tag is IProduct product)
            {
                AddToCart(product);
            }
        }

        private void AddToCart(IProduct product, int quantity = 1)
        {
            // Check if exact product already exists in cart, if so just increment quantity
            // We use name/price matching to allow distinct custom drinks
            var existingItem = _cart.FirstOrDefault(c => c.Product.Name == product.Name && c.Product.Price == product.Price);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                _cart.ResetBindings(); // Force UI to update
            }
            else
            {
                _cart.Add(new CartItem(product, quantity));
            }
        }

        private void UpdateTotal()
        {
            decimal total = _cart.Sum(item => item.TotalPrice);
            lblTotal.Text = $"Total: {total:C2}";
        }

        private void btnMorningCombo_Click(object sender, EventArgs e)
        {
            ICafeFactory factory = new MorningComboFactory();
            AddComboToCart(factory);
        }

        private void btnEveningCombo_Click(object sender, EventArgs e)
        {
            ICafeFactory factory = new EveningComboFactory();
            AddComboToCart(factory);
        }

        private void AddComboToCart(ICafeFactory factory)
        {
            // Abstract Factory pattern in action
            var drink = factory.CreateDrink();
            var food = factory.CreateFood();

            AddToCart(drink);
            AddToCart(food);
            
            MessageBox.Show("Combo added to cart!", "Combo Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCustomDrink_Click(object sender, EventArgs e)
        {
            CustomDrinkForm form = new CustomDrinkForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                 AddToCart(form.CreatedDrink);
            }
        }

        private void btnDuplicateItem_Click(object sender, EventArgs e)
        {
            if (dataGridViewCart.SelectedRows.Count > 0)
            {
                var row = dataGridViewCart.SelectedRows[0];
                var cartItem = row.DataBoundItem as CartItem;
                if (cartItem != null)
                {
                    // Prototype pattern in action
                    var clonedItem = (CartItem)cartItem.Clone();
                    clonedItem.Quantity = 1; // Always duplicate as a new single item row for demonstration, or we could increment qty
                    
                    // Actually, let's just increment the quantity of the current item
                    cartItem.Quantity++;
                    _cart.ResetBindings();
                }
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dataGridViewCart.SelectedRows.Count > 0)
            {
                var row = dataGridViewCart.SelectedRows[0];
                var cartItem = row.DataBoundItem as CartItem;
                if (cartItem != null)
                {
                    _cart.Remove(cartItem);
                }
            }
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            AdminForm form = new AdminForm();
            form.ShowDialog();
            LoadProductsFromDatabase(); // Refresh local list after admin closes
        }

        private void btnPrintInvoice_Click(object sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Cart is empty!", "Cannot Print", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(PrintInvoice_PrintPage);
            
            PrintPreviewDialog previewDialog = new PrintPreviewDialog();
            previewDialog.Document = printDocument;
            previewDialog.ShowDialog();
        }

        private void PrintInvoice_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Font font = new Font("Courier New", 12);
            Font boldFont = new Font("Courier New", 12, FontStyle.Bold);
            Font titleFont = new Font("Courier New", 18, FontStyle.Bold);

            float fontHeight = font.GetHeight();
            int startX = 50;
            int startY = 50;
            int offset = 40;

            // Draw Header
            graphics.DrawString("CAFE SHOP INVOICE", titleFont, Brushes.Black, startX, startY);
            offset += 30;
            graphics.DrawString($"Date: {DateTime.Now}", font, Brushes.Black, startX, startY + offset);
            offset += 30;
            graphics.DrawString("-------------------------------------------------", font, Brushes.Black, startX, startY + offset);
            offset += 20;

            // Draw Column Headers
            graphics.DrawString("Qty", boldFont, Brushes.Black, startX, startY + offset);
            graphics.DrawString("Item", boldFont, Brushes.Black, startX + 50, startY + offset);
            graphics.DrawString("Price", boldFont, Brushes.Black, startX + 350, startY + offset);
            offset += 20;
            graphics.DrawString("-------------------------------------------------", font, Brushes.Black, startX, startY + offset);
            offset += 20;

            // Draw Items
            foreach (var item in _cart)
            {
                graphics.DrawString(item.Quantity.ToString(), font, Brushes.Black, startX, startY + offset);
                
                string itemName = item.Product.Name;
                if (itemName.Length > 25)
                {
                    itemName = itemName.Substring(0, 25) + "...";
                }
                
                graphics.DrawString(itemName, font, Brushes.Black, startX + 50, startY + offset);
                graphics.DrawString(item.TotalPrice.ToString("C2"), font, Brushes.Black, startX + 350, startY + offset);
                offset += 25;
            }

            // Draw Footer
            offset += 10;
            graphics.DrawString("-------------------------------------------------", font, Brushes.Black, startX, startY + offset);
            offset += 20;
            
            decimal total = _cart.Sum(item => item.TotalPrice);
            graphics.DrawString($"Total: {total:C2}", boldFont, Brushes.Black, startX + 250, startY + offset);
            
            offset += 40;
            graphics.DrawString("Thank you for your visit!", font, Brushes.Black, startX, startY + offset);
        }
    }
}
