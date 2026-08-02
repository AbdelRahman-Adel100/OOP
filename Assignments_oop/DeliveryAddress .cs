using System;
using System.Collections.Generic;
using System.Text;

namespace Assignments_oop
{
    internal struct DeliveryAddress
    {
        public string Street { get; set; }
        public string City { get; set; }
        public int BuildingNumber { get; set; }
        
        public DeliveryAddress(string street, string city, int buildingNumber)
        {
            this.Street = street;
            this.City = city;
            this.BuildingNumber = buildingNumber;
        }

        public string GetFullAddress ()
        {
            return $" {BuildingNumber} {Street}, {City}";

        }
    }
}
