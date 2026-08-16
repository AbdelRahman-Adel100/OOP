using Assignments_oop.Delivery;
using Assignments_oop.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignments_oop.Shipments
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get => destinationCountry;
            set
            {
                if (!string.IsNullOrEmpty(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get => customsFee;
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (decimal)(Weight * 5) + customsFee;

        //public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        //: base(trackingCode, description, weight, deliveryFee, destination)
        //{
        //    DestinationCountry = destinationCountry;
        //    CustomsFee = customsFee;
        //}

        public InternationalShipment() 
        { }
        public override void PrintShipment()
        {
            Console.WriteLine(" ");
            Console.WriteLine("International Shipment: ");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Weight : {Weight} KG");
            Console.WriteLine($"Delivery Fee : {DeliveryFee} EGP");
            Console.WriteLine($"Destination : {Destination.GetFullAddress()}");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
            Console.WriteLine(" ");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Generating Customs Report for {DestinationCountry}");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public override Shipment DeepCopy()
        {
            InternationalShipment copy = (InternationalShipment)this.MemberwiseClone();
            if (this.Destination != null)
                copy.Destination = new DeliveryAddress { city = this.Destination.city };
            return copy;
        }
    }
}
