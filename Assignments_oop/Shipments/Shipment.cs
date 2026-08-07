using System;
using System.Collections.Generic;
using System.Text;

namespace Assignments_oop
{
    public class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight; 
        private decimal deliveryFee;

        public string TrackingCode
        {
            get => trackingCode;
            private set {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value; 
            }
        }

        public string Description
        {
            get => description;
            set {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value; 
            }
        }

        public decimal Weight
        {
            get => weight;
            set {
                if (value > 0)
                    weight = value; 
            }
        }

        public decimal DeliveryFee
        {
            get => deliveryFee;
            set { 
                if (value > 0)
                    deliveryFee = value; 
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost => deliveryFee + (decimal)(weight * 5);
        
        public Shipment(string trackingCode)
        {
            this.trackingCode = "Unknown";
            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;
            this.Destination = new DeliveryAddress("Unknown", "Unknown", 0);

            if (!string.IsNullOrWhiteSpace(trackingCode))
                this.trackingCode = trackingCode;
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            this.trackingCode = "Unknown";
            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;
            this.Destination = destination;

            if (!string.IsNullOrWhiteSpace(trackingCode)) 
                this.trackingCode = trackingCode;
            
            if (!string.IsNullOrWhiteSpace(description)) 
                this.description = description;
            
            if (weight > 0) 
                this.weight = weight;
            
            if (deliveryFee > 0) 
                this.deliveryFee = deliveryFee;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0) 
                deliveryFee = newFee;
        }

        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                weight = newWeight;
        }
        public void UpdateWeight(decimal mainWeight, decimal packingWeight)
        {
            if (mainWeight > 0 && packingWeight >= 0)
                weight = mainWeight + packingWeight;

        }


        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Weight : {Weight} KG");
            Console.WriteLine($"Delivery Fee : {DeliveryFee} EGP");
            Console.WriteLine($"Destination : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
            Console.WriteLine(" ");
        }
    }
}
