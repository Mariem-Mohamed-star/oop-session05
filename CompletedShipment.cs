using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05
{
    sealed public class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode,string trackingStatus ,string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, trackingStatus, destination) { }
        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}, ");
            Console.WriteLine($"Tracking status: {TrackingStatus}, ");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"EstimatedCost: {EstimatedCost}");
        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);
    }
}
