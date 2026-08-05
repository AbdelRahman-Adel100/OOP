namespace Assignments_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01
            #region Question01
            //a) What is the difference between a class and a struct?
            //Class : is a reference type (each copy is a reference to an object on the heap), can have inheritance and is allocated on the heap
            //Struct : is a value type (each copy is independent), cannot have inheritance and is allocated on the stack

            //b) Why are classes more suitable than structs for large applications?
            //Classes are more suitable for large applications because they are reference types, which means they can be passed around without creating copies of the entire object (This can lead to better performance and memory usage less than Struct)

            #endregion
            #region Question02
            /*

              a) Which class is the parent class?
              Shipment Class

              b) Which class is the child class?
              ExpressShipment Class

              c) What members are inherited by ExpressShipment?
              TrackingCode 

              d) Why is inheritance better than duplicating the same code in multiple classes?
              Inheritance allows for code reuse (Code Reusability), making the code more maintainable and easier to understand and reduce rebeating code in multiple classes
              */


            #endregion
            #endregion

            #region Part02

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


            // حته Perfectionicm :)
            do
            {
                Console.WriteLine("Choose an option:");
                Console.WriteLine("1. Search for a shipment");
                Console.WriteLine("2. Remove a shipment");
                Console.WriteLine("3. Print all shipments");
                Console.WriteLine("4. Exit");


                int choose = int.Parse(Console.ReadLine());
                switch (choose)
                {
                    case 1:
                        Console.Write("\nEnter Tracking Code to Search: ");
                        string searchCode = Console.ReadLine();
                        Shipment foundShipment = center[searchCode];

                        if (foundShipment != null)
                        {
                            Console.WriteLine(">>> Shipment Found:");
                            foundShipment.PrintShipment();
                        }
                        else
                        {
                            Console.WriteLine(">>> Shipment Not Found.");
                        }
                        break;

                    case 2:
                        Console.Write("\nEnter Tracking Code to Remove: ");
                        string removeCode = Console.ReadLine();

                        if (center.RemoveShipment(removeCode))
                        {
                            Console.WriteLine(">>> Shipment Removed Successfully.");
                        }
                        else
                        {
                            Console.WriteLine(">>> Shipment Not Found for Removal.");
                        }
                        break;

                    case 3:

                        Console.WriteLine("\n ");
                        Console.WriteLine("All Shipments :");
                        Console.WriteLine(" ");
                        center.PrintAllShipments();
                        break;

                    case 4:
                        return;

                    default:
                        Console.WriteLine("Invalid option selected.");
                        break;

                }
            } while (true);

            #endregion
        }
    }
}
