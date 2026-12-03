using System;
using System.IO;
using ECommerceWarehouseSystem.Models;
using ECommerceWarehouseSystem.DataStructures;
using ECommerceWarehouseSystem.Services;
using ECommerceWarehouseSystem.Utilities;

namespace ECommerceWarehouseSystem
{
    internal class Program
    {
        private static readonly ProductManager productManager =
            new ProductManager();

        private static readonly OrderManager orderManager =
            new OrderManager(productManager);

        private static readonly WarehouseManager warehouseManager =
            new WarehouseManager(orderManager);

        static void Main(string[] args)
        {
            Console.Title =
                "E-Commerce Warehouse Logistics Management System";

            // Automatically restores previously saved records.
            try
            {
                FileManager.InitializeStorage();

                FileManager.RestoreData(
                    productManager,
                    orderManager,
                    warehouseManager);
            }
            catch (Exception ex)
            {
                InputValidator.DisplayError(
                    "Data restoration failed: " + ex.Message);

                Console.WriteLine(
                    "The saved file has not been overwritten.");

                return;
            }

            while (true)
            {
                Console.Clear();

                DisplayMainMenu();

                try
                {
                    int choice =
                        InputValidator.ReadIntegerInRange(
                            "\nEnter your selection: ", 0, 10);

                    switch (choice)
                    {
                        case 1:
                            ManageProducts();
                            break;

                        case 2:
                            RegisterCustomerOrder();
                            break;

                        case 3:
                            ProcessStandardOrder();
                            break;

                        case 4:
                            ProcessPriorityOrder();
                            break;

                        case 5:
                            ManageWarehouse();
                            break;

                        case 6:
                            SearchOrderInformation();
                            break;

                        case 7:
                            DisplayAllOrders();
                            break;

                        case 8:
                            PerformSetOperations();
                            break;

                        case 9:
                            PerformanceAnalyzer
                                .RunPerformanceAnalysis();
                            break;

                        case 10:
                            DisplayStorageLocation();
                            break;

                        case 0:
                            Console.WriteLine(
                                "\nSystem terminated successfully.");

                            return;
                    }
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch (IOException ex)
                {
                    InputValidator.DisplayError(
                        "Storage operation failed: " + ex.Message);

                    Console.WriteLine(
                        "The application will close to prevent " +
                        "further data inconsistency.");

                    return;
                }
                catch (UnauthorizedAccessException ex)
                {
                    InputValidator.DisplayError(
                        "Storage access denied: " + ex.Message);

                    return;
                }
                catch (NotImplementedException ex)
                {
                    InputValidator.DisplayError(
                        "Incomplete data structure implementation: "
                        + ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    InputValidator.DisplayError(ex.Message);
                }
                catch (ArgumentException ex)
                {
                    InputValidator.DisplayError(ex.Message);
                }

                InputValidator.Pause();
            }
        }

        // Displays the primary system interface.
        private static void DisplayMainMenu()
        {
            DisplayHeader(
                "E-COMMERCE ORDER FULFILLMENT AND\n" +
                "WAREHOUSE LOGISTICS MANAGEMENT SYSTEM");

            Console.WriteLine("\nSYSTEM OVERVIEW");

            Console.WriteLine(
                $"Registered Products : {productManager.ProductCount}");

            Console.WriteLine(
                $"Total Orders        : {orderManager.TotalOrders}");

            Console.WriteLine(
                $"Standard Orders     : {orderManager.PendingStandardOrders}");

            Console.WriteLine(
                $"Priority Orders     : {orderManager.PendingPriorityOrders}");

            Console.WriteLine(
                $"Loaded Packages     : {warehouseManager.LoadedPackageCount}");

            Console.WriteLine(
                "Storage Type        : Persistent Text File");

            Console.WriteLine("\nMAIN MENU");
            Console.WriteLine(new string('-', 55));

            Console.WriteLine("[1] Product Registry Management");
            Console.WriteLine("[2] Register Customer Order");
            Console.WriteLine("[3] Process Standard Orders");
            Console.WriteLine("[4] Process Priority Orders");
            Console.WriteLine("[5] Warehouse Package Management");
            Console.WriteLine("[6] Search Order Information");
            Console.WriteLine("[7] Display Order Records");
            Console.WriteLine("[8] Perform Set Operations");
            Console.WriteLine("[9] Algorithm Performance Evaluation");
            Console.WriteLine("[10] View Data Storage Location");
            Console.WriteLine("[0] Exit System");
        }

        // PRODUCT REGISTRY MANAGEMENT
        private static void ManageProducts()
        {
            while (true)
            {
                Console.Clear();

                DisplayHeader("PRODUCT REGISTRY MANAGEMENT");

                Console.WriteLine("[1] Register New Product");
                Console.WriteLine("[2] Search Product");
                Console.WriteLine("[3] Display Registered Products");
                Console.WriteLine("[0] Return to Main Menu");

                int choice =
                    InputValidator.ReadIntegerInRange(
                        "\nEnter your selection: ", 0, 3);

                if (choice == 0)
                {
                    return;
                }

                switch (choice)
                {
                    case 1:
                        RegisterProduct();
                        break;

                    case 2:
                        SearchProduct();
                        break;

                    case 3:
                        DisplayProducts();
                        break;
                }

                InputValidator.Pause();
            }
        }

        private static void RegisterProduct()
        {
            DisplayHeader("PRODUCT REGISTRATION");

            string sku = InputValidator.ReadIdentifier(
                "Enter product SKU: ");

            string name = InputValidator.ReadRequiredString(
                "Enter product name: ");

            if (productManager.RegisterProduct(sku, name))
            {
                // Automatically saves the successful operation.
                FileManager.RecordAction(
                    "PRODUCT", sku, name);

                InputValidator.DisplaySuccess(
                    "Product successfully registered and saved.");
            }
            else
            {
                InputValidator.DisplayError(
                    "Registration failed. Duplicate or invalid product.");
            }
        }

        private static void SearchProduct()
        {
            DisplayHeader("PRODUCT INFORMATION RETRIEVAL");

            string sku = InputValidator.ReadIdentifier(
                "Enter product SKU: ");

            if (productManager.SearchProduct(
                sku, out Product product))
            {
                Console.WriteLine("\nPRODUCT INFORMATION");

                Console.WriteLine(
                    $"Product SKU  : {product.SKU}");

                Console.WriteLine(
                    $"Product Name : {product.ProductName}");
            }
            else
            {
                InputValidator.DisplayWarning(
                    "Product record was not found.");
            }
        }

        private static void DisplayProducts()
        {
            DisplayHeader("REGISTERED PRODUCT RECORDS");

            Product[] products =
                productManager.GetAllProducts();

            if (products.Length == 0)
            {
                InputValidator.DisplayWarning(
                    "No registered products available.");

                return;
            }

            Console.WriteLine(
                "{0,-20}{1,-35}",
                "PRODUCT SKU",
                "PRODUCT NAME");

            Console.WriteLine(new string('-', 55));

            foreach (Product product in products)
            {
                Console.WriteLine(
                    "{0,-20}{1,-35}",
                    product.SKU,
                    product.ProductName);
            }

            Console.WriteLine(
                $"\nTotal Registered Products: {products.Length}");
        }

        // CUSTOMER ORDER MANAGEMENT
        private static void RegisterCustomerOrder()
        {
            Console.Clear();

            DisplayHeader("CUSTOMER ORDER REGISTRATION");

            if (productManager.ProductCount == 0)
            {
                InputValidator.DisplayWarning(
                    "Register a product before creating an order.");

                return;
            }

            string orderID = InputValidator.ReadIdentifier(
                "Enter order ID: ");

            string customerName =
                InputValidator.ReadRequiredString(
                    "Enter customer name: ");

            string shippingAddress =
                InputValidator.ReadRequiredString(
                    "Enter shipping address: ");

            DisplayProducts();

            string productSKU =
                InputValidator.ReadIdentifier(
                    "\nEnter product SKU: ");

            if (!productManager.ProductExists(productSKU))
            {
                InputValidator.DisplayError(
                    "The specified product is not registered.");

                return;
            }

            int quantity =
                InputValidator.ReadPositiveInteger(
                    "Enter product quantity: ");

            Console.WriteLine("\nORDER CLASSIFICATION");

            Console.WriteLine("[0] Standard");
            Console.WriteLine("[1] VIP");
            Console.WriteLine("[2] Express");
            Console.WriteLine("[3] Expedited");

            int priorityValue =
                InputValidator.ReadIntegerInRange(
                    "Select order classification: ", 0, 3);

            OrderPriority priority =
                (OrderPriority)priorityValue;

            bool registered =
                orderManager.RegisterOrder(
                    orderID,
                    customerName,
                    shippingAddress,
                    productSKU,
                    quantity,
                    priority);

            if (registered)
            {
                FileManager.RecordAction(
                    "ORDER",
                    orderID,
                    customerName,
                    shippingAddress,
                    productSKU,
                    quantity.ToString(),
                    priority.ToString());

                InputValidator.DisplaySuccess(
                    "Customer order successfully registered and saved.");

                Console.WriteLine(
                    $"Order Classification: {priority}");

                Console.WriteLine(
                    "Order Status: Pending");
            }
            else
            {
                InputValidator.DisplayError(
                    "Order registration failed. Check the order ID, " +
                    "product information, or queue capacity.");
            }
        }

        // STANDARD ORDER PROCESSING
        private static void ProcessStandardOrder()
        {
            Console.Clear();

            DisplayHeader("STANDARD ORDER PROCESSING");

            if (orderManager.ProcessStandardOrder(
                out Order order))
            {
                FileManager.RecordAction(
                    "PROCESS_STANDARD", order.OrderID);

                InputValidator.DisplaySuccess(
                    "Standard order successfully processed and saved.");

                DisplayOrderDetails(order);
            }
            else
            {
                InputValidator.DisplayWarning(
                    "No pending standard orders available.");
            }
        }

        // PRIORITY ORDER PROCESSING
        private static void ProcessPriorityOrder()
        {
            Console.Clear();

            DisplayHeader("PRIORITY ORDER PROCESSING");

            if (orderManager.ProcessPriorityOrder(
                out Order order))
            {
                FileManager.RecordAction(
                    "PROCESS_PRIORITY", order.OrderID);

                InputValidator.DisplaySuccess(
                    "Priority order successfully processed and saved.");

                DisplayOrderDetails(order);
            }
            else
            {
                InputValidator.DisplayWarning(
                    "No pending priority orders available.");
            }
        }

        // WAREHOUSE PACKAGE MANAGEMENT
        private static void ManageWarehouse()
        {
            while (true)
            {
                Console.Clear();

                DisplayHeader("WAREHOUSE PACKAGE MANAGEMENT");

                Console.WriteLine(
                    $"Loaded Packages: {warehouseManager.LoadedPackageCount}");

                Console.WriteLine("\n[1] Load Package");
                Console.WriteLine("[2] Dispatch Package");
                Console.WriteLine("[3] Inspect Top Package");
                Console.WriteLine("[0] Return to Main Menu");

                int choice =
                    InputValidator.ReadIntegerInRange(
                        "\nEnter your selection: ", 0, 3);

                if (choice == 0)
                {
                    return;
                }

                switch (choice)
                {
                    case 1:
                        LoadWarehousePackage();
                        break;

                    case 2:
                        DispatchWarehousePackage();
                        break;

                    case 3:
                        InspectTopPackage();
                        break;
                }

                InputValidator.Pause();
            }
        }

        private static void LoadWarehousePackage()
        {
            DisplayHeader("PACKAGE LOADING");

            string orderID =
                InputValidator.ReadIdentifier(
                    "Enter processed order ID: ");

            if (warehouseManager.LoadPackage(
                orderID, out Package package))
            {
                FileManager.RecordAction(
                    "LOAD_PACKAGE", package.OrderID);

                InputValidator.DisplaySuccess(
                    "Package successfully loaded and saved.");

                Console.WriteLine(
                    $"Package ID: {package.PackageID}");

                Console.WriteLine(
                    $"Order ID  : {package.OrderID}");
            }
            else
            {
                InputValidator.DisplayError(
                    "Package loading failed. Verify the order status " +
                    "or warehouse capacity.");
            }
        }

        private static void DispatchWarehousePackage()
        {
            DisplayHeader("PACKAGE DISPATCH");

            if (warehouseManager.DispatchPackage(
                out Package package))
            {
                FileManager.RecordAction(
                    "DISPATCH_PACKAGE", package.OrderID);

                InputValidator.DisplaySuccess(
                    "Package successfully dispatched and saved.");

                Console.WriteLine(
                    $"Package ID: {package.PackageID}");

                Console.WriteLine(
                    $"Order ID  : {package.OrderID}");
            }
            else
            {
                InputValidator.DisplayWarning(
                    "No valid package is available for dispatch.");
            }
        }

        private static void InspectTopPackage()
        {
            DisplayHeader("PACKAGE INSPECTION");

            if (warehouseManager.PeekPackage(
                out Package package))
            {
                Console.WriteLine(
                    $"Package ID: {package.PackageID}");

                Console.WriteLine(
                    $"Order ID  : {package.OrderID}");

                Console.WriteLine(
                    "Status    : Awaiting Dispatch");
            }
            else
            {
                InputValidator.DisplayWarning(
                    "The warehouse package stack is empty.");
            }
        }

        // ORDER INFORMATION RETRIEVAL
        private static void SearchOrderInformation()
        {
            Console.Clear();

            DisplayHeader("ORDER INFORMATION RETRIEVAL");

            string orderID =
                InputValidator.ReadIdentifier(
                    "Enter order ID: ");

            if (orderManager.SearchOrder(
                orderID, out Order order))
            {
                InputValidator.DisplaySuccess(
                    "Order record successfully retrieved.");

                DisplayOrderDetails(order);
            }
            else
            {
                InputValidator.DisplayWarning(
                    "Order record was not found.");
            }
        }

        private static void DisplayOrderDetails(Order order)
        {
            Console.WriteLine("\nCUSTOMER ORDER INFORMATION");
            Console.WriteLine(new string('-', 55));

            Console.WriteLine(
                $"Order ID         : {order.OrderID}");

            Console.WriteLine(
                $"Customer Name    : {order.CustomerName}");

            Console.WriteLine(
                $"Shipping Address : {order.ShippingAddress}");

            Console.WriteLine(
                $"Product SKU      : {order.ProductSKU}");

            Console.WriteLine(
                $"Quantity         : {order.Quantity}");

            Console.WriteLine(
                $"Priority         : {order.Priority}");

            Console.WriteLine(
                $"Order Status     : {order.Status}");
        }

        private static void DisplayAllOrders()
        {
            Console.Clear();

            DisplayHeader("CUSTOMER ORDER RECORDS");

            Order[] orders = orderManager.GetAllOrders();

            if (orders.Length == 0)
            {
                InputValidator.DisplayWarning(
                    "No registered customer orders available.");

                return;
            }

            Console.WriteLine(
                "{0,-15}{1,-25}{2,-15}{3,-15}",
                "ORDER ID",
                "CUSTOMER",
                "PRIORITY",
                "STATUS");

            Console.WriteLine(new string('-', 70));

            foreach (Order order in orders)
            {
                Console.WriteLine(
                    "{0,-15}{1,-25}{2,-15}{3,-15}",
                    order.OrderID,
                    order.CustomerName,
                    order.Priority,
                    order.Status);
            }

            Console.WriteLine(
                $"\nTotal Registered Orders: {orders.Length}");
        }

        // FUNDAMENTAL SET OPERATIONS
        private static void PerformSetOperations()
        {
            Console.Clear();

            DisplayHeader("PRODUCT REGISTRY SET OPERATIONS");

            Console.WriteLine(
                "Set A represents the registered product SKUs.");

            DisplaySet(
                "Set A",
                productManager.GetRegisteredSKUs());

            CustomSet<string> requestedProducts =
                new CustomSet<string>();

            int numberOfProducts =
                InputValidator.ReadIntegerInRange(
                    "\nEnter number of requested SKUs: ", 1, 100);

            for (int i = 0; i < numberOfProducts; i++)
            {
                string sku =
                    InputValidator.ReadIdentifier(
                        $"Enter requested SKU {i + 1}: ");

                if (!requestedProducts.Add(sku))
                {
                    InputValidator.DisplayWarning(
                        "Duplicate SKU ignored.");
                }
            }

            DisplaySet(
                "\nSet B - Requested Products",
                requestedProducts.ToArray());

            Console.WriteLine("\nSET OPERATIONS");

            Console.WriteLine("[1] Union (A U B)");
            Console.WriteLine("[2] Intersection");
            Console.WriteLine("[3] Difference (A - B)");
            Console.WriteLine("[4] Difference (B - A)");
            Console.WriteLine("[0] Return to Main Menu");

            int choice =
                InputValidator.ReadIntegerInRange(
                    "\nSelect set operation: ", 0, 4);

            switch (choice)
            {
                case 1:
                    DisplaySet(
                        "Union Result",
                        productManager.PerformUnion(
                            requestedProducts).ToArray());

                    break;

                case 2:
                    DisplaySet(
                        "Intersection Result",
                        productManager.PerformIntersection(
                            requestedProducts).ToArray());

                    break;

                case 3:
                    DisplaySet(
                        "Difference Result (A - B)",
                        productManager.PerformDifference(
                            requestedProducts).ToArray());

                    break;

                case 4:
                    DisplaySet(
                        "Difference Result (B - A)",
                        productManager.GetUnregisteredProducts(
                            requestedProducts).ToArray());

                    break;
            }
        }

        private static void DisplaySet(
            string label, string[] elements)
        {
            Console.WriteLine(
                $"{label}: " +
                "{" + string.Join(", ", elements) + "}");

            Console.WriteLine(
                $"Number of Unique Elements: {elements.Length}");
        }

        // PERSISTENT STORAGE INFORMATION
        private static void DisplayStorageLocation()
        {
            Console.Clear();

            DisplayHeader("PERSISTENT DATA STORAGE");

            Console.WriteLine(
                "Storage Method : Text File-Based Storage");

            Console.WriteLine(
                "File Format    : TXT");

            Console.WriteLine(
                "Saving Method  : Automatic");

            Console.WriteLine(
                "Loading Method : Automatic");

            Console.WriteLine(
                "\nDATA FILE LOCATION:");

            Console.WriteLine(
                FileManager.GetStorageLocation());

            Console.WriteLine(
                "\nStorage File Exists: " +
                (FileManager.HasSavedData() ? "Yes" : "No"));

            Console.WriteLine(
                "\nSuccessful system operations are automatically saved.");
        }

        // STANDARDIZED SYSTEM HEADER
        private static void DisplayHeader(string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(new string('=', 55));

            Console.WriteLine(title);

            Console.WriteLine(new string('=', 55));

            Console.ResetColor();
        }
    }
}