using Assignments_oop.Delivery;
using Assignments_oop.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignments_oop.Shipments
{
    public abstract partial class Shipment 
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        public DeliveryAddress Destination { get; set; }

        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();

        public string TrackingCode
        {
            get => trackingCode;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

       public string Description
       {
            get => description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        } 

        public decimal Weight
        {
            get => weight;
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

       public decimal DeliveryFee
        {
            get => deliveryFee;
            set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        } 


        //public virtual decimal EstimatedCost => deliveryFee + (decimal)(weight * 5);


        public static int TotalShipmentsCreated { get; set; }
        
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public Shipment()
        {
            TotalShipmentsCreated++;
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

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

        public Shipment(string trackingCode, decimal weight, DeliveryAddress destination)
        {
            this.trackingCode = "Unknown";
           // this.description = "Unknown";
            this.weight = 1;
           // this.deliveryFee = 50;
            this.Destination = destination;

            if (!string.IsNullOrWhiteSpace(trackingCode))
                this.trackingCode = trackingCode;

            //if (!string.IsNullOrWhiteSpace(description))
            //    this.description = description;

            if (weight > 0)
                this.weight = weight;

            //if (deliveryFee > 0)
            //    this.deliveryFee = deliveryFee;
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

        public Shipment CopyShipment()
        {
           //مش نافع علشان abstract class
           //return new Shipment(this.trackingCode, this.description, this.weight, this.deliveryFee, this.Destination);
           return ShallowCopy();
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }

        public abstract Shipment DeepCopy();

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }

    }
}
