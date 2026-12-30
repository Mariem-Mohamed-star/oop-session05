using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05
{
    public partial class Shipment
    {
        private string trackingstatus;
        private string trackingCode;
        public string TrackingCode
        {
            get { return trackingCode; }
        }
        public string TrackingStatus
        {
            get { return trackingstatus; }
        }
        public void UpdateTrackingStatus(string status)
        {
            trackingstatus = !string.IsNullOrWhiteSpace(status) ? status : trackingstatus;
            OnTrackingStatusChanged(status);
        }
        public string GetTrackingStatus() => $"Shipment {TrackingCode} is {TrackingStatus}.";
        partial void OnTrackingStatusChanged(string newStatus);

    }
}
