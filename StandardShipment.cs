using OOP_Session05;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {

        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string trackingStatus, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, trackingStatus, destination)
        {
            Console.WriteLine("Standard Shipment Created.");
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}, ");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"EstimatedCost: {EstimatedCost}");
        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";
        public decimal CalculateInsurance() => EstimatedCost * 0.05m;
        public override string ToString() => "Standard Shipment";

    }
}
