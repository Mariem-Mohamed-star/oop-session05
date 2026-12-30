using OOP_Session05;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public sealed override void GenerateCustomsReport()
        {

        }

        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string trackingStatus, DeliveryAddress destination, string destinationcountry, decimal customsfee)
            : base(trackingCode, trackingStatus, description, weight, deliveryFee, destination, destinationcountry, customsfee)
        {
        }
    }
}
