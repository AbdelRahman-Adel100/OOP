using System;
using System.Collections.Generic;
using System.Text;

namespace Assignments_oop
{
    internal struct DeliveryCentre
    {
            private Shipment[] shipments;
            private int index;

            private Shipment[] ShipmentsArray
            {
                get
                {
                    if (shipments == null)
                    {
                        shipments = new Shipment[10];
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
                        if (ShipmentsArray[i].trackingcode == trackingCode)
                        {
                            return ShipmentsArray[i];
                        }
                    }
                    return default(Shipment); 
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                if (index < 10)
                {
                    ShipmentsArray[index] = shipment;
                    index++;
                    return true;
                }
                return false; 
            }
        }

    }
