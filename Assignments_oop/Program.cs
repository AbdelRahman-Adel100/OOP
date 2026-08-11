using Assignments_oop.Delivery;
using Assignments_oop.Shipments;

namespace Assignments_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01 Q1
            /*
              Q1  Abstraction

            a)  What is Abstraction in Object-Oriented Programming?
            -> Abstraction is a fundamental concept in OOP that focuses on simplifying complex systems by modeling classes based on 
            the essential properties and behaviors ,it allows to hide unnecessary implementation details and expose only the relevant features of an object

            b)  Why is abstraction considered one of the four pillars of OOP?
            -> Because it reduces complexity and increase reusability and allows to create modular and maintainable code

             */
            #endregion

            #region Part01 Q2
            /*
             Q2  Abstract Classes vs. Interfaces

            a)  What is the difference between an Abstract Class and an Interface?
            -> Abstract class can have both abstract and non-abstract methods and fields and properties,
            Interface can only have abstract methods (in C# 8.0 and later interfaces can also have default implementations)

            b)  When would you choose an Interface instead of an Abstract Class?
            -> when you want to define a contract that multiple classes can implement
             
            c)  Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            -> No, a class cannot inherit from multiple abstract classes (C# does not support multiple inheritance), but it can implement multiple interfaces
             */

            #endregion

            #region Part02

            DeliveryAddress standardAddress = new DeliveryAddress("Cairo", "standardStreet", 45);
            DeliveryAddress expressAddress = new DeliveryAddress("Alex", "expressStreet", 60);
            DeliveryAddress internationalAddress = new DeliveryAddress("Germany", "internationalStreet", 100);

            StandardShipment standard = new StandardShipment("SH001", "Laptop", 500, 95m, standardAddress);
            ExpressShipment express = new ExpressShipment("SH002", "Phones", 50, 100m, expressAddress, 7800m);
            InternationalShipment international = new InternationalShipment("SH003", "Cars", 52500, 8900m, internationalAddress, "America", 70000m);


            DeliveryCenter center = new DeliveryCenter("Delivery Center name");
            Console.WriteLine($"Delivery Center: {center.CenterName}");

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            standard.PrintShipment();
            express.PrintShipment();
            international.PrintShipment();
            Console.WriteLine("========================================");
            Console.WriteLine("Tracking Status: \n");
            center.PrintTrackingStatuses();
            Console.WriteLine("========================================");
            Console.WriteLine("Insurance: \n");

            DeliveryReport report = new DeliveryReport();
            report.PrintInsurance(standard);
            report.PrintInsurance(express);
            report.PrintInsurance(international);

            Console.WriteLine(" ");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
        

            #endregion

        }
    }
}
