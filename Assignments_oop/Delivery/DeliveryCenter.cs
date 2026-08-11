using Assignments_oop.Interfaces;
using Assignments_oop.Shipments;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignments_oop.Delivery
{
    public class DeliveryCenter
    {
        public string CenterName { get; set; }
        private Shipment[] shipments;
        private int index;

        public DeliveryCenter(string name)
        {
            CenterName = name;
            shipments = new Shipment[20];
            index = 0;
        }
        private Shipment[] ShipmentsArray
        {
            get
            {
                if (shipments == null)
                {
                    shipments = new Shipment[20];
                }
                return shipments;
            }
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < ShipmentsArray.Length)
                    return ShipmentsArray[index];

                return default(Shipment);
            }
            set
            {
                if (index >= 0 && index < ShipmentsArray.Length)
                {
                    ShipmentsArray[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < index; i++)
                {
                    if (ShipmentsArray[i].TrackingCode == trackingCode)
                    {
                        return ShipmentsArray[i];
                    }
                }
                return default(Shipment);
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (index < 20)
            {
                ShipmentsArray[index] = shipment;
                index++;
                return true;
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < index; i++)
            {
                if (ShipmentsArray[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < index - 1; j++)
                    {
                        ShipmentsArray[j] = ShipmentsArray[j + 1];
                    }

                    ShipmentsArray[index - 1] = null;
                    index--;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"Delivery Center : {CenterName}");
            Console.WriteLine(" ");

            for (int i = 0; i < index; i++)
            {
                Shipment s = ShipmentsArray[i];
                s.PrintShipment();
                Console.WriteLine("\n ");
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (Shipment s in ShipmentsArray)
            {
                if (s is ITrackable t)
                {
                    Console.WriteLine(t.GetTrackingStatus());
                }
            }
        }

        public void PrintInsuranceCosts()
        {
            foreach (Shipment s in ShipmentsArray)
            {
                if (s is IInsurable i)
                {
                    Console.WriteLine(i.CalculateInsurance());
                }
            }
        }
    
    }
}
