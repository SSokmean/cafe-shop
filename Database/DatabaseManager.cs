using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using CafeShop.Models;

namespace CafeShop.Database
{
    public class DatabaseManager
    {
        private static DatabaseManager _instance;
        private static readonly object _lock = new object();
        private readonly string _connectionString;

        // Private constructor ensures Singleton pattern
        private DatabaseManager()
        {
            _connectionString = "Data Source=cafeshop.db";
            InitializeDatabase();
        }

        public static DatabaseManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new DatabaseManager();
                        }
                    }
                }
                return _instance;
            }
        }

        private void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(_connectionString))
            {
                connection.Open();
                var tableCommand = connection.CreateCommand();
                tableCommand.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Products (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Price DECIMAL(10, 2) NOT NULL,
                        Category TEXT NOT NULL,
                        ImagePath TEXT
                    )";
                tableCommand.ExecuteNonQuery();
                
                // Seed / ensure default data exists
                EnsureDefaultProducts(connection);
            }
        }

        private void EnsureDefaultProducts(SqliteConnection connection)
        {
            var defaultProducts = new List<(string Name, decimal Price, string Category, string ImagePath)>
            {
                ("Espresso", 2.50m, "Drink", "espresso.png"),
                ("Latte", 4.00m, "Drink", "latte.png"),
                ("Cappuccino", 4.50m, "Drink", "cappuccino.png"),
                ("Americano", 3.00m, "Drink", "americano.png"),
                ("Mocha", 4.50m, "Drink", "mocha.png"),
                ("Matcha Latte", 5.00m, "Drink", "matcha.png"),
                ("Iced Tea", 2.50m, "Drink", "icedtea.png"),
                ("Croissant", 3.00m, "Food", "croissant.png"),
                ("Blueberry Muffin", 3.50m, "Food", "muffin.png"),
                ("Cheesecake", 4.50m, "Food", "cheesecake.png"),
                ("Chocolate Chip Cookie", 2.00m, "Food", "cookie.png"),
                ("Sandwich", 5.50m, "Food", "sandwich.png")
            };

            foreach (var p in defaultProducts)
            {
                var checkCmd = connection.CreateCommand();
                checkCmd.CommandText = "SELECT COUNT(1) FROM Products WHERE Name = @Name";
                checkCmd.Parameters.AddWithValue("@Name", p.Name);
                
                var exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;

                if (!exists)
                {
                    var insertCmd = connection.CreateCommand();
                    insertCmd.CommandText = "INSERT INTO Products (Name, Price, Category, ImagePath) VALUES (@Name, @Price, @Category, @ImagePath)";
                    insertCmd.Parameters.AddWithValue("@Name", p.Name);
                    insertCmd.Parameters.AddWithValue("@Price", p.Price);
                    insertCmd.Parameters.AddWithValue("@Category", p.Category);
                    insertCmd.Parameters.AddWithValue("@ImagePath", p.ImagePath);
                    insertCmd.ExecuteNonQuery();
                }
            }
        }

        public SqliteConnection GetConnection()
        {
            return new SqliteConnection(_connectionString);
        }
        
        // CRUD Operations
        
        public List<IProduct> GetAllProducts()
        {
            var products = new List<IProduct>();
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT * FROM Products";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var id = reader.GetInt32(0);
                        var name = reader.GetString(1);
                        var price = reader.GetDecimal(2);
                        var category = reader.GetString(3);
                        var imagePath = reader.IsDBNull(4) ? "" : reader.GetString(4);

                        if (category == "Drink")
                        {
                            products.Add(new Drink { Id = id, Name = name, Price = price, Category = category, ImagePath = imagePath });
                        }
                        else
                        {
                            products.Add(new Food { Id = id, Name = name, Price = price, Category = category, ImagePath = imagePath });
                        }
                    }
                }
            }
            return products;
        }

        public void AddProduct(IProduct product)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO Products (Name, Price, Category, ImagePath) VALUES (@Name, @Price, @Category, @ImagePath)";
                command.Parameters.AddWithValue("@Name", product.Name);
                command.Parameters.AddWithValue("@Price", product.Price);
                command.Parameters.AddWithValue("@Category", product.Category);
                command.Parameters.AddWithValue("@ImagePath", product.ImagePath ?? "");
                command.ExecuteNonQuery();
            }
        }

        public void UpdateProduct(IProduct product)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "UPDATE Products SET Name = @Name, Price = @Price, Category = @Category, ImagePath = @ImagePath WHERE Id = @Id";
                command.Parameters.AddWithValue("@Name", product.Name);
                command.Parameters.AddWithValue("@Price", product.Price);
                command.Parameters.AddWithValue("@Category", product.Category);
                command.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(product.ImagePath) ? "" : product.ImagePath);
                command.Parameters.AddWithValue("@Id", product.Id);
                command.ExecuteNonQuery();
            }
        }

        public void DeleteProduct(int id)
        {
            using (var connection = GetConnection())
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Products WHERE Id = @Id";
                command.Parameters.AddWithValue("@Id", id);
                command.ExecuteNonQuery();
            }
        }
    }
}
