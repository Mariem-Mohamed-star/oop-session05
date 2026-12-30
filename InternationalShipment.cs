using OOP_Session05;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string destinationcountry;

        public string DestinationCountry
        {
            get { return destinationcountry; }
            set { destinationcountry = !string.IsNullOrWhiteSpace(value) ? value : destinationcountry; }
        }
        private decimal customsfee;

        public decimal CustomsFee
        {
            get { return customsfee; }
            set { customsfee = value >= 0 ? value : customsfee; }
        }


        public InternationalShipment(string trackingCode, string trackingStatus, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationcountry, decimal customsfee)
            : base(trackingCode, description, weight, deliveryFee, trackingStatus, destination)
        {
            this.DestinationCountry = destinationcountry;
            this.CustomsFee = customsfee;
            Console.WriteLine("International Shipment Created.");

        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;
        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}, ");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"EstimatedCost: {EstimatedCost}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs fee: {CustomsFee}");
        }

        public virtual void GenerateCustomsReport()
        {

        }
        public string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";
        public decimal CalculateInsurance() => EstimatedCost * 0.12m;
        public override string ToString() => "International Shipment";
    }
}
