// Models/NoDiscount.cs
namespace ShopManagementSystem.Models
{
    public class NoDiscount : IDiscount
    {
        public double CalculatePrice(double price)
        {
            return price;
        }

        public string GetDescription()
        {
            return "Без скидки";
        }

        public IDiscount Clone()
        {
            return new NoDiscount();
        }
    }
}