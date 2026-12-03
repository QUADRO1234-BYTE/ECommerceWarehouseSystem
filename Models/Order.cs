using System;

namespace ECommerceWarehouseSystem.Models
{
    public enum OrderPriority
    {
        Standard = 0,
        VIP = 1,
        Express = 2,
        Expedited = 3
    }

    public enum OrderStatus
    {
        Pending,
        Processed,
        Loaded,
        Dispatched
    }

    public class Order
    {
        public string OrderID { get; }
        public string CustomerName { get; }
        public string ShippingAddress { get; }
        public string ProductSKU { get; }
        public int Quantity { get; }

        public OrderPriority Priority { get; }
        public OrderStatus Status { get; private set; }

        // Initializes customer order information.
        public Order(
            string orderID,
            string customerName,
            string shippingAddress,
            string productSKU,
            int quantity,
            OrderPriority priority)
        {
            OrderID = orderID;
            CustomerName = customerName;
            ShippingAddress = shippingAddress;
            ProductSKU = productSKU;
            Quantity = quantity;
            Priority = priority;
            Status = OrderStatus.Pending;
        }

        // Updates the order through valid status transitions.
        internal void AdvanceStatus(OrderStatus newStatus)
        {
            bool validTransition =
                (Status == OrderStatus.Pending &&
                 newStatus == OrderStatus.Processed) ||

                (Status == OrderStatus.Processed &&
                 newStatus == OrderStatus.Loaded) ||

                (Status == OrderStatus.Loaded &&
                 newStatus == OrderStatus.Dispatched);

            if (!validTransition)
            {
                throw new InvalidOperationException(
                    "Invalid order status transition.");
            }

            Status = newStatus;
        }
    }
}