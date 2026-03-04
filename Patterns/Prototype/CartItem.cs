using CafeShop.Models;
using System;

namespace CafeShop.Patterns.Prototype
{
    public class CartItem : ICloneable
    {
        public IProduct Product { get; set; }
        public int Quantity { get; set; }

        public CartItem(IProduct product, int quantity)
        {
            Product = product;
            Quantity = quantity;
        }

        // Prototype pattern - Clone Method allows duplicating an item
        // Useful if someone wants 2 of the exact same highly customized DrinkBuilder drink 
        // without going through the builder steps again.
        public object Clone()
        {
            // Shallow copy works here since the Product instance can be shared
            // If the Product class had complex reference types that needed deep copying, 
            // we would implement ICloneable on the Drink/Food models too.
            return new CartItem(this.Product, this.Quantity);
        }
        
        // Helper to clone with a specific quantity changes (e.g. Duplicate but I just want 1 more)
        public CartItem CloneWithQuantity(int qty)
        {
            var clone = (CartItem)Clone();
            clone.Quantity = qty;
            return clone;
        }

        public decimal TotalPrice => Product.Price * Quantity;
    }
}
