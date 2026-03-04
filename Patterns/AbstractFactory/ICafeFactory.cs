using CafeShop.Models;
using CafeShop.Patterns.FactoryMethod;

namespace CafeShop.Patterns.AbstractFactory
{
    // The Abstract Factory Interface
    public interface ICafeFactory
    {
        Drink CreateDrink();
        Food CreateFood();
    }

    // Concrete Factory 1: Morning Combo (Coffee + Croissant)
    public class MorningComboFactory : ICafeFactory
    {
        public Drink CreateDrink()
        {
            return (Drink)ProductFactory.CreateProduct("Drink", "Morning Coffee (Combo)", 2.00m);
        }

        public Food CreateFood()
        {
            return (Food)ProductFactory.CreateProduct("Food", "Fresh Croissant (Combo)", 2.50m);
        }
    }

    // Concrete Factory 2: Evening Combo (Tea + Muffin)
    public class EveningComboFactory : ICafeFactory
    {
        public Drink CreateDrink()
        {
            return (Drink)ProductFactory.CreateProduct("Drink", "Evening Tea (Combo)", 1.50m);
        }

        public Food CreateFood()
        {
            return (Food)ProductFactory.CreateProduct("Food", "Blueberry Muffin (Combo)", 3.00m);
        }
    }
}
