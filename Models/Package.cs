using System;

namespace ECommerceWarehouseSystem.Models
{
    public class Package
    {
        public string PackageID { get; }
        public string OrderID { get; }

        // Initializes warehouse package information.
        public Package(string packageID, string orderID)
        {
            PackageID = packageID;
            OrderID = orderID;
        }
    }
}