using System;
using ECommerceWarehouseSystem.Models;
using ECommerceWarehouseSystem.DataStructures;

namespace ECommerceWarehouseSystem.Services
{
    public class ProductManager
    {
        private readonly CustomSet<string> productRegistry;
        private readonly CustomMap<string, Product> products;

        // Initializes product management components.
        public ProductManager()
        {
            productRegistry = new CustomSet<string>();
            products = new CustomMap<string, Product>();
        }

        public int ProductCount
        {
            get { return products.Count; }
        }

        // Registers a product with a unique SKU.
        public bool RegisterProduct(string sku, string productName)
        {
            if (string.IsNullOrWhiteSpace(sku) ||
                string.IsNullOrWhiteSpace(productName))
            {
                return false;
            }

            sku = sku.Trim().ToUpperInvariant();
            productName = productName.Trim();

            if (productRegistry.Contains(sku))
            {
                return false;
            }

            Product product = new Product(sku, productName);

            if (!products.Add(sku, product))
            {
                return false;
            }

            productRegistry.Add(sku);

            return true;
        }

        // Verifies whether a product is registered.
        public bool ProductExists(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
            {
                return false;
            }

            sku = sku.Trim().ToUpperInvariant();

            return productRegistry.Contains(sku);
        }

        // Verifies a product through recursive search.
        public bool ProductExistsRecursive(string sku)
        {
            if (string.IsNullOrWhiteSpace(sku))
            {
                return false;
            }

            sku = sku.Trim().ToUpperInvariant();

            return productRegistry.ContainsRecursive(sku);
        }

        // Retrieves information using the product SKU.
        public bool SearchProduct(string sku, out Product product)
        {
            sku = sku.Trim().ToUpperInvariant();

            return products.TryGetValue(sku, out product);
        }

        // Retrieves all registered products.
        public Product[] GetAllProducts()
        {
            return products.GetValues();
        }

        // Retrieves all registered product identifiers.
        public string[] GetRegisteredSKUs()
        {
            return productRegistry.ToArray();
        }

        // Combines registered and requested product identifiers.
        public CustomSet<string> PerformUnion(
            CustomSet<string> requestedProducts)
        {
            return productRegistry.Union(requestedProducts);
        }

        // Identifies matching product identifiers.
        public CustomSet<string> PerformIntersection(
            CustomSet<string> requestedProducts)
        {
            return productRegistry.Intersection(requestedProducts);
        }

        // Identifies registered but unrequested products.
        public CustomSet<string> PerformDifference(
            CustomSet<string> requestedProducts)
        {
            return productRegistry.Difference(requestedProducts);
        }

        // Identifies requested but unregistered products.
        public CustomSet<string> GetUnregisteredProducts(
            CustomSet<string> requestedProducts)
        {
            return requestedProducts.Difference(productRegistry);
        }
    }
}