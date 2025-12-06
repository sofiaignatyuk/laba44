// Models/Product.cs
using System;

namespace ShopManagementSystem.Models
{
    public class Product
    {
        public string Name { get; set; }
        public double BasePrice { get; set; }
        public IDiscount Discount { get; set; }

        // Конструкторы
        public Product() { }

        public Product(string name, double price, IDiscount discount)
        {
            Name = name;
            BasePrice = price;
            Discount = discount;
        }

        // Методы
        public double GetFinalPrice()
        {
            return Discount?.CalculatePrice(BasePrice) ?? BasePrice;
        }

        public double GetDiscountAmount()
        {
            return BasePrice - GetFinalPrice();
        }

        public string GetDiscountDescription()
        {
            return Discount?.GetDescription() ?? "Без скидки";
        }

        public override string ToString()
        {
            return $"{Name} - {BasePrice:C} ({GetDiscountDescription()})";
        }
    }
}