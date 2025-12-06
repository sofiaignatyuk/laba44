// Models/Shop.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace ShopManagementSystem.Models
{
    public class Shop
    {
        private List<Product> _products = new List<Product>();

        // Свойства
        public List<Product> Products => _products;

        // Методы
        public void AddProduct(Product product)
        {
            _products.Add(product);
        }

        public void RemoveProduct(Product product)
        {
            _products.Remove(product);
        }

        public void RemoveProductAt(int index)
        {
            if (index >= 0 && index < _products.Count)
                _products.RemoveAt(index);
        }

        public void UpdateProduct(int index, Product updatedProduct)
        {
            if (index >= 0 && index < _products.Count)
                _products[index] = updatedProduct;
        }

        public Product FindCheapestProduct()
        {
            if (_products.Count == 0)
                return null;

            return _products.OrderBy(p => p.GetFinalPrice()).First();
        }

        public void SortByName()
        {
            _products = _products.OrderBy(p => p.Name).ToList();
        }

        public void SortByPrice()
        {
            _products = _products.OrderBy(p => p.GetFinalPrice()).ToList();
        }

        public int GetProductCount()
        {
            return _products.Count;
        }

        public bool IsEmpty()
        {
            return _products.Count == 0;
        }

        // Методы для работы с файлами
        public void SaveToFile(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (var product in _products)
                {
                    writer.WriteLine($"{product.Name}|{product.BasePrice}|{product.GetDiscountDescription()}");
                }
            }
        }

        public void LoadFromFile(string filePath)
        {
            _products.Clear();

            if (!File.Exists(filePath))
                return;

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length >= 2)
                {
                    string name = parts[0];
                    double price = double.Parse(parts[1]);

                    IDiscount discount = new NoDiscount();
                    if (parts.Length >= 3 && parts[2].Contains("%"))
                    {
                        string discountStr = parts[2].Replace("% скидка", "").Trim();
                        if (double.TryParse(discountStr, out double percent))
                        {
                            discount = new PercentDiscount(percent);
                        }
                    }

                    _products.Add(new Product(name, price, discount));
                }
            }
        }
    }
}