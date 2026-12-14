using System;
using System.Collections.Generic;
using System.Linq;

namespace MiniShopSystem
{
    // Encapsulates the product list and handles CRUD operations
    internal class Inventory
    {
        // Kept private so external classes cannot modify the list directly
        private readonly List<Product> _products = new List<Product>();
        private int _nextId = 1;

        // Validates inputs, assigns the next ID, and adds a new product
        public Product AddProduct(string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Product name cannot be empty.", nameof(name));
            }

            if (price < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");
            }

            var product = new Product
            {
                Id = _nextId++,
                Name = name.Trim(),
                Price = price
            };

            _products.Add(product);
            return product;
        }

        // Returns a copy of the list so callers cannot accidentally alter internal state
        public List<Product> GetAllProducts()
        {
            return new List<Product>(_products);
        }

        public Product? GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }

        // Finds a product by ID and updates its name and price
        public bool UpdateProduct(int id, string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name) || price < 0)
            {
                return false;
            }

            var existing = GetProductById(id);
            if (existing == null)
            {
                return false;
            }

            existing.Name = name.Trim();
            existing.Price = price;
            return true;
        }

        // Removes a product from the list if the ID exists
        public bool DeleteProduct(int id)
        {
            var existing = GetProductById(id);
            if (existing == null)
            {
                return false;
            }

            return _products.Remove(existing);
        }
    }
}