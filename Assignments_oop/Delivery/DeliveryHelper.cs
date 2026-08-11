using Assignments_oop.Shipments;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignments_oop.Delivery
{
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();

            string typeName = shipment.GetType().Name.Replace("Shipment", " Shipment");
            Console.WriteLine($"{typeName} Printed Successfully.\n");
        }
    }
}
