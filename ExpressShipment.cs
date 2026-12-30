using OOP_Session05;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05
{
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal extrafee;

        public decimal ExtraFee
        {
            get { return extrafee; }
            set { extrafee = value >= 0 ? value : extrafee; }
        }

        public ExpressShipment(string trackingCode, string trackingStatus, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal ExtraFee) : base(trackingCode, description, weight, deliveryFee, trackingStatus, destination)
        {
            this.ExtraFee = ExtraFee;
            Console.WriteLine("Express Shipment Created.");
        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;
        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}, ");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"EstimatedCost: {EstimatedCost}");
            Console.WriteLine($"Extra fee: {ExtraFee}");
        }
        public string GetTrackingStatus() => $"Shipment {TrackingCode}  has been Delivered.";
        public decimal CalculateInsurance() => EstimatedCost * 0.08m;
        public override string ToString() => "Express Shipment";

    }
}
