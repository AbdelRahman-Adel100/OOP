using Assignments_oop.Delivery;
using Assignments_oop.Shipments;

namespace Assignments_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part02 (Practical)

            DeliveryUtilities.PrintSystemTitle();

            int initialization = Shipment.GetTotalShipmentsCreated();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            StandardShipment s1 = new StandardShipment 
            { 
                TrackingCode = "SH001", Weight = 3, Destination = new DeliveryAddress { city = "Cairo" } 
            };
            
            s1.TrackingStatus = "In Transit";
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment s2 = new ExpressShipment 
            {
                TrackingCode = "SH002", Weight = 2, Destination = new DeliveryAddress { city = "Cairo" } 
            };
            
            s2.TrackingStatus = "Out For Delivery";
            Console.WriteLine("Express Shipment Created");

            InternationalShipment s3 = new InternationalShipment { 
                TrackingCode = "SH003", Weight = 8, Destination = new DeliveryAddress { city = "Cairo" } 
            };
            
            s3.TrackingStatus = "Delivered";
            Console.WriteLine("International Shipment Created");

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            // 1. Object Copying 
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Shipment shipment02 = s1;
            Console.WriteLine($"Original Shipment : {s1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {shipment02.TrackingCode}");
            Console.WriteLine($"Same Object : {ReferenceEquals(s1, shipment02)}\n");

            // 2. Shallow Copy 
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Shipment shallowCopy = s1.ShallowCopy();
            Console.WriteLine($"Original Shipment Address : {s1.Destination.city}");
            Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.city}\n");

            Console.WriteLine("Changing copied shipment address");
            shallowCopy.Destination.city = "Giza";

            Console.WriteLine($"Original Shipment Address : {s1.Destination.city}");
            Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.city}\n");
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(s1.Destination, shallowCopy.Destination)}\n");

            s1.Destination.city = "Cairo";

            // 3. Deep Copy 
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Shipment deepCopy = s1.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {s1.Destination.city}");
            Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.city}\n");

            Console.WriteLine("Changing copied shipment address...\n");
            deepCopy.Destination.city = "Giza";

            Console.WriteLine($"Original Shipment Address : {s1.Destination.city}");
            Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.city}\n");
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(s1.Destination, deepCopy.Destination)}\n");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Console.WriteLine(s1.GetSummary());
            Console.WriteLine(s2.GetSummary());
            Console.WriteLine(s3.GetSummary());
            Console.WriteLine();
            Console.WriteLine($"{s1.TrackingCode} Is Delivered : {s1.IsDelivered()}");
            Console.WriteLine($"{s3.TrackingCode} Is Delivered : {s3.IsDelivered()}\n");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            s1.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Delivery Center");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}\n");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Method");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            s2.UpdateTrackingStatus("Delivered");
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
            DeliveryUtilities.PrintSeparator();

            #endregion
        }
    }
}
