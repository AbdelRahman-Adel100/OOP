using Assignments_oop.Shipments;

namespace Assignments_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01 Part01
            //Q1  Overloading, Overriding, and Binding
            /*   
               a)  What is the difference between Method Overloading and Method Overriding

                Overloading : A class can have multiple methods with the same name but different parameters (different type, number, or order of parameters)
                Overriding : is a feature that allows a child class to provide a specific implementation of a method that is already defined in its parent class

               b)  What is the difference between Static Binding and Dynamic Binding?

                Static Binding : The method is determined at [compile time] based on the reference type (Early Binding)
                Dynamic Binding : The method is determined at [runtime] based on the actual object type (Late Binding)
            */
            #endregion
            #region Question02 Part01
            //Q2 Sealed Classes and Methods
            /*
             a)  What is the purpose of the sealed keyword when applied to a class?
            it prevents other classes from inheriting from the sealed class

            b)  What is the difference between a sealed class and a sealed method?
            A sealed class cannot be inherited by other classes
            A sealed method cannot be overridden

            c)  Can a sealed method be overridden? Why?
            No, a sealed method cannot be overridden because it is marked as final and cannot be modified in derived classes

             */

            #endregion

            #region Part02 Partical

            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();
            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine("Enter Shipments Data");
            Console.WriteLine(" ");

            Console.WriteLine("\n 1. Standard Shipment ");

            Console.Write("Tracking Code : ");
                string standardCode = Console.ReadLine();
            Console.Write("Description : "); 
                string standardDesc = Console.ReadLine();
            Console.Write("Weight : "); 
                decimal standardWeight = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee : ");
                decimal standardFee = decimal.Parse(Console.ReadLine());
            Console.Write("City : "); 
                string standardCity = Console.ReadLine();
            Console.Write("Street : ");
                string standardStreet = Console.ReadLine();
            Console.Write("Building Number : "); 
                int standardBldg = int.Parse(Console.ReadLine());

            DeliveryAddress standardAddress = new DeliveryAddress(standardCity, standardStreet, standardBldg);
            StandardShipment standard = new StandardShipment(standardCode, standardDesc, standardWeight, standardFee, standardAddress);

            if (center.AddShipment(standard)) 
                Console.WriteLine(" Shipment Added Successfully\n");

          
            Console.WriteLine(" 2. Express Shipment ");

            Console.Write("Tracking Code: "); 
                string expressCode = Console.ReadLine();
            Console.Write("Description: "); 
                string expressDesc = Console.ReadLine();
            Console.Write("Weight: "); 
                decimal expressWeight = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee: "); 
                decimal expressFee = decimal.Parse(Console.ReadLine());
            Console.Write("City: "); 
                string expressCity = Console.ReadLine();
            Console.Write("Street: "); 
                string expressStreet = Console.ReadLine();
            Console.Write("Building Number: "); 
                int expressBldg = int.Parse(Console.ReadLine());
            Console.Write("Extra Fee: "); 
                decimal expressExtraFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress expressAddress = new DeliveryAddress(expressCity, expressStreet, expressBldg);
            ExpressShipment express = new ExpressShipment(expressCode, expressDesc, expressWeight, expressFee, expressAddress, expressExtraFee);

            if (center.AddShipment(express)) 
                Console.WriteLine(" Shipment Added Successfully\n");


            Console.WriteLine(" 3. International Shipment ");

            Console.Write("Tracking Code : "); 
                string interCode = Console.ReadLine();
            Console.Write("Description : "); 
                string interDesc = Console.ReadLine();
            Console.Write("Weight : "); 
                decimal interWeight = decimal.Parse(Console.ReadLine());
            Console.Write("Delivery Fee : "); 
                decimal interFee = decimal.Parse(Console.ReadLine());
            Console.Write("City : "); 
                string interCity = Console.ReadLine();
            Console.Write("Street : "); 
                string interStreet = Console.ReadLine();
            Console.Write("Building Number : "); 
                int interBldg = int.Parse(Console.ReadLine());
            Console.Write("Destination Country : "); 
                string interCountry = Console.ReadLine(); 
            Console.Write("Customs Fee : "); 
                decimal interCustomsFee = decimal.Parse(Console.ReadLine()); 

            DeliveryAddress interAddress = new DeliveryAddress(interCity, interStreet, interBldg);
            InternationalShipment international = new InternationalShipment(interCode, interDesc, interWeight, interFee, interAddress, interCountry, interCustomsFee);

            if (center.AddShipment(international))
                Console.WriteLine(" Shipment Added Successfully.\n");


            do
            {
                Console.WriteLine("1.Search for a shipment");
                Console.WriteLine("2.Remove a shipment");
                Console.WriteLine("3.Print all shipments ");
                Console.WriteLine("4.Test DeliveryHelper");
                Console.WriteLine("5.Test UpdateWeight Overloading");
                Console.WriteLine("6.Test Mixed Shipments Array");
                Console.WriteLine("7.Exit");
                Console.Write("\n Choose an option: ");

                int option = int.Parse(Console.ReadLine());
                Console.WriteLine(); 

                switch (option)
                {
                    case 1:
                        Console.Write("Enter Tracking Code to Search: ");
                        string searchCode = Console.ReadLine();
                        Shipment foundShipment = center[searchCode];

                        if (foundShipment != null)
                        {
                            Console.WriteLine("\n Shipment Found:");
                            foundShipment.PrintShipment();
                        }
                        else
                        {
                            Console.WriteLine("\n Shipment Not Found.");
                        }
                        break;

                    case 2:
                        Console.Write("Enter Tracking Code to Remove: ");
                        string removeCode = Console.ReadLine();

                        if (center.RemoveShipment(removeCode))
                        {
                            Console.WriteLine("\n Shipment Removed Successfully.");
                        }
                        else
                        {
                            Console.WriteLine("\n Shipment Not Found for Removal.");
                        }
                        break;

                    case 3:
                        Console.WriteLine("All Shipments in Center:");
                        center.PrintAllShipments(); 
                        break;

                    case 4:
                        Console.WriteLine("Testing DeliveryHelper on choosen Shipment:");

                        int choose = int.Parse(Console.ReadLine());
                        Console.WriteLine();
                        Console.WriteLine("1.(Standard) Shipment:");
                        Console.WriteLine("2.(Express) Shipment:");
                        Console.WriteLine("3.(international) Shipment:");

                        switch (choose)
                        {
                            case 1:
                                DeliveryHelper.PrintShipmentDetails(standard);
                                break;
                            case 2:
                                DeliveryHelper.PrintShipmentDetails(express);
                                break;
                            case 3:
                                DeliveryHelper.PrintShipmentDetails(international);
                                break;
                            default:
                                Console.WriteLine("Invalid option selected, Please try again");
                                break;
                        }
                                break;

                    case 5:
                        Console.WriteLine($"Original Weight of (Standard) Shipment: {standard.Weight} KG");

                        Console.Write("Enter new weight (Version 1): ");
                        decimal newWeight1 = decimal.Parse(Console.ReadLine());
                        standard.UpdateWeight(newWeight1); 
                    Console.WriteLine($"Weight updated to: {standard.Weight} KG\n");

                        Console.Write("Enter base weight (Version 2): ");
                        decimal baseW = decimal.Parse(Console.ReadLine());
                        Console.Write("Enter packing weight: ");
                        decimal packW = decimal.Parse(Console.ReadLine());
                        standard.UpdateWeight(baseW, packW); 
                    Console.WriteLine($"Weight updated (with packing) to: {standard.Weight} KG");
                        break;

                    case 6:
                        Console.WriteLine("Printing Mixed Array of Shipments :");
                        Shipment[] mixedShipments = new Shipment[] { standard, express, international }; 
                        foreach (Shipment s in mixedShipments)
                        {
                            Console.WriteLine($"\n {s.GetType().Name}");
                            s.PrintShipment(); 
                        }
                        break;

                    case 7:
                        return;

                    default:
                        Console.WriteLine("Invalid option selected, Please try again");
                        break;
                }
            } while (true);

            #endregion

        }
    }
}
