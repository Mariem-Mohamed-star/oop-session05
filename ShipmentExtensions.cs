using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            return $" Tracking Code: {shipment.TrackingCode} | Shipment Type: {shipment.ToString()} | Weight: {shipment.Weight} | Tracking Status: {shipment.GetTrackingStatus()}";
        }
        public static  bool IsDelivered(this Shipment shipment)
        {
            return shipment.GetTrackingStatus() == $"Shipment {shipment.TrackingCode} is Delivered.";
        }
    }
}
