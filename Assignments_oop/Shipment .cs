using System;
using System.Collections.Generic;
using System.Text;

namespace Assignments_oop
{
    internal struct Shipment
    {
        private string TrackingCode;
        private string Description;
        private double Weight;
        private decimal DeliveryFee;

        public string trackingcode
        {
            get
            {
                return TrackingCode;
            }
           private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Tracking code cannot be null or empty");
                }
                TrackingCode = value;
            }
        }
        public string description
        {
            get
            {
                return Description;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Description cannot be null or empty");
                }
                Description = value;
            }
        }
        public double weight
        {
            get
            {
                return Weight;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Weight must be greater than 0");
                }
                Weight = value;
            }
        }
       public decimal deliveryFee
        {
            get
            {
                return DeliveryFee;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Delivery fee must be greater than 0");
                }
                DeliveryFee = value;
            }
        }
        public DeliveryAddress Destination { get; set; }

        public decimal EstimatedCost => deliveryFee + (decimal)(weight * 5);

        public Shipment(string TrackingCode)
        {
            this.TrackingCode = "Unknown";

            if (string.IsNullOrWhiteSpace(TrackingCode))
            {
                this.TrackingCode = "Unknown";
            }else
                this.TrackingCode = TrackingCode;


            this.Description = "Unknown";
            this.Weight = 1;
            this.DeliveryFee = 50;
            this.Destination = new DeliveryAddress();

        }

        public Shipment(string TrackingCode, string Description, double Weight, decimal DeliveryFee, DeliveryAddress Destination)
        {
            this.TrackingCode = "Unknown";
            this.Description = "Unknown";
            this.Weight = 1;
            this.DeliveryFee = 50;
            this.Destination = Destination;

            if (!string.IsNullOrWhiteSpace(TrackingCode))
                this.TrackingCode = TrackingCode;

            if (!string.IsNullOrWhiteSpace(Description))
                this.Description = Description;

            if (Weight > 0)
                this.Weight = Weight;

            if (DeliveryFee > 0)
                this.DeliveryFee = DeliveryFee; 
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void PrintShipment() { 
            Console.WriteLine($"Tracking Code: {trackingcode}");
            Console.WriteLine($"Description: {description}");
            Console.WriteLine($"Weight: {weight} KG");
            Console.WriteLine($"Delivery Fee: {deliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

}

