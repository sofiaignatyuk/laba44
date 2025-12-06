// Models/IDiscount.cs
namespace ShopManagementSystem.Models
{
    public interface IDiscount
    {
        double CalculatePrice(double price);
        string GetDescription();
        IDiscount Clone();
    }
}