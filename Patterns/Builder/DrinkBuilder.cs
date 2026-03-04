using CafeShop.Models;

namespace CafeShop.Patterns.Builder
{
    public class DrinkBuilder
    {
        private Drink _drink;

        public DrinkBuilder(string name, decimal basePrice)
        {
            _drink = new Drink { Name = name, Price = basePrice };
        }

        public DrinkBuilder SetSize(string size)
        {
            _drink.Size = size;
            if(size == "Large") _drink.Price += 1.00m;
            if(size == "Small") _drink.Price -= 0.50m;
            return this;
        }

        public DrinkBuilder SetTemperature(string temperature)
        {
            _drink.Temperature = temperature; // "Hot" or "Iced"
            return this;
        }

        public DrinkBuilder SetSugarLevel(int percentage)
        {
            _drink.SugarLevel = percentage; // e.g., 0, 50, 100, 150
            return this;
        }

        public DrinkBuilder SetMilkType(string milkType)
        {
            _drink.MilkType = milkType; // "Regular", "Oat", "Almond"
            if (milkType == "Oat" || milkType == "Almond")
            {
                _drink.Price += 0.75m;
            }
            return this;
        }

        public Drink Build()
        {
            // Give a unique name if customized
            _drink.Name = $"{_drink.Size} {_drink.Temperature} {_drink.Name} ({_drink.SugarLevel}% Sugar, {_drink.MilkType} Milk)";
            return _drink;
        }
    }
}
