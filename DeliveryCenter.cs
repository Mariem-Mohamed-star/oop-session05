using OOP_Session05;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05
{
    public class DeliveryCenter
    {

        static private int current = 0;
        private Shipment[] Shipments;
        private string centername;

        public Driver Driver { get; set; }

        public string CenterName
        {
            get { return centername; }
            set { centername = value; }
        }

        public DeliveryCenter(string name)
        {
            CenterName = !string.IsNullOrWhiteSpace(name) ? name : "Un known";
            Shipments = new Shipment[20];
        }
        public Shipment this[int index]
        {
            get
            {
                if (index < current && index >= 0)
                {
                    return Shipments[index];
                }
                return default;
            }
            set
            {
                if (index < current && index > 1)
                {
                    Shipments[index] = value;
                }
            }
        }
        public Shipment this[string? trackingCode]
        {
            get
            {
                if (trackingCode != null)
                    foreach (var i in Shipments)
                    {
                        if (trackingCode == i.TrackingCode) return i;
                    }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (current < 10)
            {
                this.Shipments[current++] = shipment;
                Console.WriteLine("Shipment Added Successfully");
                return true;
            }
            return false;
        }

        public bool RemoveShipment(string trackingcode)
        {
            for (int i = 0; i < current; i++)
            {
                if (trackingcode == Shipments[i].TrackingCode)
                {
                    Shipments[i] = null!;
                    Console.WriteLine("Shipment Removed Successfully");
                    return true;

                }
            }
            return false;

        }

        public void PrintAllShipments()
        {
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine($"{DeliveryUtilities.PrintSystemTitle} {centername}");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine($"Driver: {Driver.FullName}");
            DeliveryUtilities.PrintSeparator();
            for (int i = 0; i < 20 && Shipments[i] != null; i++)
            {
                Shipments[i].PrintShipment();
                DeliveryUtilities.PrintSeparator();
            }
        }
        public void PrintTrackingStatuses()
        {
            Console.WriteLine("Tracking Status");
            foreach (ITrackable i in Shipments)
            {
                if (i == null) break;
                Console.WriteLine("Tracking status: " + i.GetTrackingStatus());
            }
            DeliveryUtilities.PrintSeparator();
        }
        public void PrintInsuranceCost()
        {
            Console.WriteLine("Insurance");
            foreach (IInsurable i in Shipments)
            {
                if (i == null) break;
                Console.WriteLine($"{i.ToString()} Insurance: " + i.CalculateInsurance());
            }
            DeliveryUtilities.PrintSeparator();
        }

    }
}
