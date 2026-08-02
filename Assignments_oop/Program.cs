namespace Assignments_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Part01
            #region Question01
            //a. What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            /*
             Here DeliveryAddress is struct so when a DeliveryAddress variable is copied into another variable a new copy of the data is created
            If the copy is modified it does not affect the original variable (struct is a value type)
            */

            //b. What happens when a Customer variable is copied into another variable and one variable modifies the object?
            /*
             Here Customer is class so when a Customer variable is copied into another variable both variables point to the same object in memory
            If one variable modifies the object the changes are reflected in both variables (class is a reference type)
            */
            #endregion
            #region Question02

            //a) Identify at least three problems with this design from an encapsulation perspective.
            /*
             1. The fields of the class are public which allows direct access to the internal state of the object
             2. There are no getter or setter methods to control access to the fields
             3. The class does not enforce any validation or constraints on the data being set
             */

            //b) How can private fields and public properties improve this design?

            /*
             public field allow anyone to control the internal objects, But private field can encapsulate internal objects
            
            properties can make validation and control access (Setters and Getters)

            */

            #endregion
            #endregion

            #region Part02

            #region DeliveryAddress struct

            // copy DeliveryAddress struct

            //DeliveryAddress mainaddress = new DeliveryAddress
            //{
            //    Street = "Main Street",
            //    City = "Alexandria",
            //    BuildingNumber = 12
            //};
            //DeliveryAddress copyaddress = mainaddress;

            //Console.WriteLine($"Main Address: {mainaddress.Street} {mainaddress.City}, {mainaddress.BuildingNumber}"); //It will print: Main Street Alexandria, 12


            //copyaddress.Street = "Tahrir";
            //copyaddress.City = "Cairo";
            //copyaddress.BuildingNumber = 456;


            //Console.WriteLine($"Copy Address: {copyaddress.Street} {copyaddress.City}, {copyaddress.BuildingNumber}"); //It will print: Tahrir Cairo, 456



            #endregion


            // a. Create a DeliveryCenter
            DeliveryCentre center = new DeliveryCentre();

            // b & c. Read data for three shipments and add them
            for (int i = 0; i < 3; i++)
            {

                Console.WriteLine($"\nEnter Shipment {i + 1} Data");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string desc = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal fee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int bldgNum = int.Parse(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(city, street, bldgNum);
                Shipment shipment = new Shipment(code, desc, weight, fee, address);

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment added successfully.");
                }
            }

            // d. Print the three shipments using the integer indexer
            Console.WriteLine("\n--- All Shipments ---");
            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
            }

            // e & f. Ask for tracking code and Search using string indexer
            Console.Write("\nEnter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (foundShipment.trackingcode != null && foundShipment.trackingcode != "Unknown")
            {       
                Console.WriteLine($"\nShipment found: {foundShipment.trackingcode} - {foundShipment.description}");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("\nShipment not found.");
            }

            // h. Demonstrate the DeliveryAddress struct copy behavior
            Console.WriteLine("\n--- Struct Copy Test ---");
            DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);

            // Copy struct
            DeliveryAddress copiedAddress = originalAddress;

            // Modify the copy only
            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {originalAddress.GetFullAddress()}");
            Console.WriteLine($"Copied Address:   {copiedAddress.GetFullAddress()}");

        }


            #endregion

    }
}
    