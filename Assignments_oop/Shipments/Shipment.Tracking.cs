using System;
using System.Collections.Generic;
using System.Text;

namespace Assignments_oop.Shipments
{
    public abstract partial class Shipment
    {
        public string TrackingStatus { get; set; }

        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}

