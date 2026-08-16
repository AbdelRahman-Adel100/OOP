using Assignments_oop.Delivery;
using Assignments_oop.Shipments;

namespace Assignments_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Part01
            /*
                Q1  Object Copying

               a) What happens when you assign one object variable to another object variable?
               -> The Reference of the object is copied, so both variables point to the same object in memory
    
               b) Does assigning one object to another create a new object? Explain.
               -> No, it doesn't create a new object
               It only copy the reference to the existing object

               c) What is the difference between copying an object and copying its reference?
               -> Copying an object creates a new instance of the object with the same values,
                while copying its reference means both variables point to the same object in memory
                any changes made through one reference will affect the other since they refer to the same object
            */

            /*
             Q2  Shallow Copy vs Deep Copy
            
            a) What is a Shallow Copy?
            -> A shallow copy creates a new object and copies the non-static fields 

            b) What is a Deep Copy?
            -> A deep copy creates a new object and copies all fields
            
            c) What happens to reference-type members when a Shallow Copy is created?
            -> reference-type members are copied by reference, both the original and the copy point to the same object in memory
            
            d) What happens to reference-type members when a Deep Copy is created?
            -> reference-type members are also copied , creating new instances of the referenced objects
               This ensures that the copied object and the original object are completely independent
            
            e) Give one situation where Deep Copy would be safer than Shallow Copy.
            -> when an object contains mutable reference types (like a List or another Class)
             */

            /*
             Q3  Static Members
            a) What is a static field, and how is it different from an instance field?
            -> a static field belongs to the class itself and is shared among all instances, but an instance field belongs to a specific object and has a unique value per object

            b) What is a static method? Can a static method directly access instance members?
            -> a static method belongs to the class rather than to any specific instance of the class
            and it cannot directly access instance members
            
            c) What is a static constructor, and when is it executed?
            -> it is used to initialize static data. It is executed automatically exactly once, before the first instance is created or any static member is referenced
            
            d) What is a static class? Can you create an object from a static class?
            -> a static class can only contain static members
               No, you cannot create an object from a static class
             */

            /*
             Q4  Extension Methods
            a) What is an Extension Method?
            -> it's a static method that allows you to add methods to existing types without creating a new derived type
            
            b) What keyword must be used in the first parameter of an extension method?
            -> this
            
            c) Where must an extension method be declared?
            -> in a static class

            d) Can an extension method access private members of the class it extends?
            -> No

             */

            /*
             
             Q5  Partial Classes and Partial Methods
            a) What is a Partial Class?
            -> a partial class allows you to split the definition of a class across multiple files
            
            b) Why would a developer split one class into multiple files?
            -> to organize large classes, allow multiple developers to work on the same class simultaneously

            c) What is a Partial Method?
            -> a method that is declared in one part of a partial class and can be implemented in another part of the same partial class (optional)

            d) What happens if a declared partial method has no implementation?
            -> the compiler removes the method declaration and all calls to it

             */
            #endregion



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
