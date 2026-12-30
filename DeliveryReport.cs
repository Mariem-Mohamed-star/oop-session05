using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine("Tracking status: " + shipment.GetTrackingStatus());

        }
        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine("Shipment insurance cost: " + shipment.CalculateInsurance());
        }

    }
}
