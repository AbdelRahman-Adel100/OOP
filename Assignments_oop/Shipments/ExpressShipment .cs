using Assignments_oop.Delivery;
using Assignments_oop.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignments_oop.Shipments
{
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
      //  public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
      //: base(trackingCode, description, weight, deliveryFee, destination)
      //  {
      //      ExtraFee = extraFee;
      //  }


        private decimal extraFee;

        public ExpressShipment()
        {}

        public decimal ExtraFee
        {
            get => extraFee;
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (decimal)(Weight * 5) + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine(" ");
            Console.WriteLine("Express Shipment:  ");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Weight : {Weight} KG");
            Console.WriteLine($"Delivery Fee : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee : {ExtraFee} EGP");
            Console.WriteLine($"Destination : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
            Console.WriteLine(" ");

        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }

        public override Shipment DeepCopy()
        {
            ExpressShipment copy = (ExpressShipment)this.MemberwiseClone();
            if (this.Destination != null)
                copy.Destination = new DeliveryAddress { city = this.Destination.city };
            return copy;
        }

    }
}
