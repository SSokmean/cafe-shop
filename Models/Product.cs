namespace CafeShop.Models
{
    public interface IProduct
    {
        int Id { get; set; }
        string Name { get; set; }
        decimal Price { get; set; }
        string Category { get; set; } // e.g., "Drink", "Food"
        string ImagePath { get; set; } 
    }

    public class Drink : IProduct
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; } = "Drink";
        public string ImagePath { get; set; }
        
        // Drink specific properties
        public string Size { get; set; } = "Medium";
        public string Temperature { get; set; } = "Hot";
        public int SugarLevel { get; set; } = 100;
        public string MilkType { get; set; } = "Regular";
    }

    public class Food : IProduct
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; } = "Food";
        public string ImagePath { get; set; }
        
        // Food specific properties
        public bool IsHeated { get; set; } = true;
    }
}
