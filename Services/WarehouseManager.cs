using System;
using ECommerceWarehouseSystem.Models;
using ECommerceWarehouseSystem.DataStructures;

namespace ECommerceWarehouseSystem.Services
{
    public class WarehouseManager
    {
        private readonly CustomStack<Package> packageStack;
        private readonly OrderManager orderManager;

        // Initializes warehouse management components.
        public WarehouseManager(OrderManager orderManager)
        {
            this.orderManager = orderManager;
            packageStack = new CustomStack<Package>();
        }

        // Returns the number of loaded packages.
        public int LoadedPackageCount
        {
            get { return packageStack.Count; }
        }

        // Loads a processed customer order into the stack.
        public bool LoadPackage(string orderID, out Package package)
        {
            package = default!;

            if (packageStack.IsFull())
            {
                return false;
            }

            if (!orderManager.SearchOrder(orderID, out Order order))
            {
                return false;
            }

            if (order.Status != OrderStatus.Processed)
            {
                return false;
            }

            string packageID = "PKG-" + order.OrderID;

            package = new Package(packageID, order.OrderID);

            packageStack.Push(package);

            order.AdvanceStatus(OrderStatus.Loaded);

            return true;
        }

        // Removes the most recently loaded package for dispatch.
        public bool DispatchPackage(out Package package)
        {
            package = default!;

            if (packageStack.IsEmpty())
            {
                return false;
            }

            Package topPackage = packageStack.Peek();

            if (!orderManager.SearchOrder(
                topPackage.OrderID, out Order order))
            {
                return false;
            }

            if (order.Status != OrderStatus.Loaded)
            {
                return false;
            }

            package = packageStack.Pop();

            order.AdvanceStatus(OrderStatus.Dispatched);

            return true;
        }

        // Retrieves the top package without removing it.
        public bool PeekPackage(out Package package)
        {
            if (packageStack.IsEmpty())
            {
                package = default!;
                return false;
            }

            package = packageStack.Peek();

            return true;
        }

        // Determines whether the warehouse stack is empty.
        public bool IsWarehouseEmpty()
        {
            return packageStack.IsEmpty();
        }

        // Determines whether the warehouse stack is full.
        public bool IsWarehouseFull()
        {
            return packageStack.IsFull();
        }
    }
}