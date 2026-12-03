using System;
using ECommerceWarehouseSystem.Models;
using ECommerceWarehouseSystem.DataStructures;

namespace ECommerceWarehouseSystem.Services
{
    public class OrderManager
    {
        private readonly ProductManager productManager;
        private readonly CustomQueue<Order> standardOrders;
        private readonly CustomPriorityQueue<Order> priorityOrders;
        private readonly CustomMap<string, Order> orderRecords;

        // Initializes order management components.
        public OrderManager(ProductManager productManager)
        {
            this.productManager = productManager;

            standardOrders = new CustomQueue<Order>();
            priorityOrders = new CustomPriorityQueue<Order>();
            orderRecords = new CustomMap<string, Order>();
        }

        public int TotalOrders
        {
            get { return orderRecords.Count; }
        }

        public int PendingStandardOrders
        {
            get { return standardOrders.Count; }
        }

        public int PendingPriorityOrders
        {
            get { return priorityOrders.Count; }
        }

        // Registers and classifies a customer order.
        public bool RegisterOrder(
            string orderID,
            string customerName,
            string shippingAddress,
            string productSKU,
            int quantity,
            OrderPriority priority)
        {
            if (string.IsNullOrWhiteSpace(orderID) ||
                string.IsNullOrWhiteSpace(customerName) ||
                string.IsNullOrWhiteSpace(shippingAddress) ||
                string.IsNullOrWhiteSpace(productSKU) ||
                quantity <= 0)
            {
                return false;
            }

            if (!Enum.IsDefined(typeof(OrderPriority), priority))
            {
                return false;
            }

            orderID = orderID.Trim().ToUpperInvariant();
            productSKU = productSKU.Trim().ToUpperInvariant();

            if (orderRecords.ContainsKey(orderID))
            {
                return false;
            }

            if (!productManager.ProductExists(productSKU))
            {
                return false;
            }

            if (priority == OrderPriority.Standard &&
                standardOrders.IsFull())
            {
                return false;
            }

            if (priority != OrderPriority.Standard &&
                priorityOrders.IsFull())
            {
                return false;
            }

            Order order = new Order(
                orderID,
                customerName.Trim(),
                shippingAddress.Trim(),
                productSKU,
                quantity,
                priority);

            if (!orderRecords.Add(orderID, order))
            {
                return false;
            }

            try
            {
                if (priority == OrderPriority.Standard)
                {
                    standardOrders.Enqueue(order);
                }
                else
                {
                    priorityOrders.Enqueue(
                        order, (int)priority);
                }
            }
            catch
            {
                orderRecords.Remove(orderID);
                throw;
            }

            return true;
        }

        // Processes the earliest registered standard order.
        public bool ProcessStandardOrder(out Order order)
        {
            if (standardOrders.IsEmpty())
            {
                order = default!;
                return false;
            }

            order = standardOrders.Dequeue();
            order.AdvanceStatus(OrderStatus.Processed);

            return true;
        }

        // Processes the highest-priority pending order.
        public bool ProcessPriorityOrder(out Order order)
        {
            if (priorityOrders.IsEmpty())
            {
                order = default!;
                return false;
            }

            order = priorityOrders.Dequeue();
            order.AdvanceStatus(OrderStatus.Processed);

            return true;
        }

        // Retrieves a customer order using its identifier.
        public bool SearchOrder(string orderID, out Order order)
        {
            if (string.IsNullOrWhiteSpace(orderID))
            {
                order = default!;
                return false;
            }

            orderID = orderID.Trim().ToUpperInvariant();

            return orderRecords.TryGetValue(orderID, out order);
        }

        // Retrieves all customer order records.
        public Order[] GetAllOrders()
        {
            return orderRecords.GetValues();
        }

        // Verifies whether an order is already registered.
        public bool OrderExists(string orderID)
        {
            if (string.IsNullOrWhiteSpace(orderID))
            {
                return false;
            }

            orderID = orderID.Trim().ToUpperInvariant();

            return orderRecords.ContainsKey(orderID);
        }
    }
}