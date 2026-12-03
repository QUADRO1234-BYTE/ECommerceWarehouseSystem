using System;

namespace ECommerceWarehouseSystem.Models
{
    public class Product
    {
        public string SKU { get; }
        public string ProductName { get; }

        // Initializes product information.
        public Product(string sku, string productName)
        {
            SKU = sku;
            ProductName = productName;
        }
    }
}