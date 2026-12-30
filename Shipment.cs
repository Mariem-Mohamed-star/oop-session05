using OOP_Session05;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05
{
    public abstract partial class Shipment : ITrackable
    {

        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;
        public static int TotalShipmentsCreated ;

        static Shipment()
        {
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Shipment System Initialized");
            DeliveryUtilities.PrintSeparator();
            TotalShipmentsCreated = 0;
        }
        public Shipment(string trackingCode)
        {
            description = "Unknown";
            weight = 1;
            DeliveryFee = 50;
            destination = new DeliveryAddress();
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                throw new ArgumentNullException("Please enter valid tracking code.");
            }
            this.trackingCode = trackingCode;
            TotalShipmentsCreated++;

        }
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string trackingStatus, DeliveryAddress deliveryAddress) : this(trackingCode)
        {
            this.description = description;
            this.weight = weight;
            this.deliveryFee = deliveryFee;
            this.Destination = deliveryAddress;
            this.trackingstatus=trackingStatus;
            TotalShipmentsCreated++;
        }

        public string Description

        {
            get { return description; }
            set
            {
                description = !String.IsNullOrWhiteSpace(value) ? value : description;
            }
        }
        public decimal Weight

        {
            get { return weight; }
            set
            {
                weight = value > 0 ? value : weight;
            }
        }
        public decimal DeliveryFee

        {
            get { return deliveryFee; }
            private set { }
        }

        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }
        public abstract decimal EstimatedCost { get; }
        public void UpdateDeliveryFee(decimal newFee)
        {
            deliveryFee = newFee > 0 ? newFee : deliveryFee;
        }
        public abstract void PrintShipment();


        public void weight_update(decimal weight)
        {
            Weight = weight;
        }
        public void weight_update(decimal weight, decimal extra_packing)
        {
            Weight = weight + extra_packing;
        }

        public Shipment CopyShipment()
        {
            return (Shipment)MemberwiseClone();
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }
        public Shipment DeepCopy()
        {
            DeliveryAddress destination = new() { City = Destination.City , BuildingNumber=Destination.BuildingNumber, Street=Destination.Street};
            Shipment shipment = new StandardShipment(trackingCode,description,weight,deliveryFee, trackingstatus, destination);
            return shipment;
        }
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }

    }
}
