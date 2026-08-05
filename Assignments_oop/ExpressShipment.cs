using System;
using System.Collections.Generic;
using System.Text;

namespace Assignments_oop
{
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get => extraFee;
            set { 
                if (value >= 0) 
                    extraFee = value; 
            }
        }

        public override decimal EstimatedCost => base.EstimatedCost + extraFee;

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
      : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
    }
}
