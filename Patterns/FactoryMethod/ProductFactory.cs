using CafeShop.Models;
using System;

namespace CafeShop.Patterns.FactoryMethod
{
    public class ProductFactory
    {
        // Factory Method pattern
        public static IProduct CreateProduct(string type, string name, decimal price, string imagePath = "")
        {
            switch (type.ToLower())
            {
                case "drink":
                    return new Drink { Name = name, Price = price, ImagePath = imagePath };
                case "food":
                    return new Food { Name = name, Price = price, ImagePath = imagePath };
                default:
                    throw new ArgumentException("Invalid product type");
            }
        }
    }
}
