using Assignments_oop.Delivery;
using Assignments_oop.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignments_oop.Shipments
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        //public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        //: base(trackingCode, description, weight, deliveryFee, destination)
        //{ }

        public StandardShipment(string trackingCode, decimal weight, DeliveryAddress destination)
       : base(trackingCode, weight, destination)
        { }

        public StandardShipment()
        { }

        public override decimal EstimatedCost => DeliveryFee + (decimal)(Weight * 5);
        public override void PrintShipment()
        {
            Console.WriteLine(" ");
            Console.WriteLine("Standard Shipment: ");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Weight : {Weight} KG");
            Console.WriteLine($"Delivery Fee : {DeliveryFee} EGP");
            Console.WriteLine($"Destination : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
            Console.WriteLine(" ");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        public override Shipment DeepCopy()
        {
            StandardShipment copy = (StandardShipment)this.MemberwiseClone();
            if (this.Destination != null)
                copy.Destination = new DeliveryAddress { city = this.Destination.city };
            return copy;
        }

    }
}
