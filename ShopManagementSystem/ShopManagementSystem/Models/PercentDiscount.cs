// Models/PercentDiscount.cs
namespace ShopManagementSystem.Models
{
    public class PercentDiscount : IDiscount
    {
        private double _percent;

        public PercentDiscount(double percent)
        {
            _percent = percent;
        }

        public double CalculatePrice(double price)
        {
            return price * (1 - _percent / 100.0);
        }

        public string GetDescription()
        {
            return $"{_percent}% скидка";
        }

        public double GetPercent() => _percent;

        public IDiscount Clone()
        {
            return new PercentDiscount(_percent);
        }
    }
}