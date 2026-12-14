using System;
using System.Collections.Generic;

namespace MiniShopSystem
{
    // Manager inherits from User and handles shop inventory actions
    internal class Manager : User
    {
        public Inventory ShopInventory { get; } = new Inventory();

        public Product AddInventoryItem(string name, decimal price)
        {
            return ShopInventory.AddProduct(name, price);
        }

        public List<Product> ViewInventory()
        {
            return ShopInventory.GetAllProducts();
        }

        public bool EditInventoryItem(int id, string name, decimal price)
        {
            return ShopInventory.UpdateProduct(id, name, price);
        }

        public bool RemoveInventoryItem(int id)
        {
            return ShopInventory.DeleteProduct(id);
        }

        // Overrides User.ManageSystem to show manager-specific inventory status
        public override string ManageSystem()
        {
            return $"Manager managing shop inventory ({ShopInventory.GetAllProducts().Count} items).";
        }
    }
}