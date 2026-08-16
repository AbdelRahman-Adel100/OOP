using System;
using System.Collections.Generic;
using System.Text;

namespace Assignments_oop.Delivery
{
    public class DeliveryAddress
    {
        public string city { get; set; }
        public string street { get; set; }
        public int buildingNumber { get; set; }

        public DeliveryAddress()
        { }
        public DeliveryAddress(string City, string Street, int BuildingNumber)
        {
            this.city = City;
            this.street = Street;
            this.buildingNumber = BuildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{buildingNumber} {street} Street, {city}";
        }
    }
}
