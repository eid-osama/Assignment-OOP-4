using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_3
{
    internal class PriorityInternationalShipment : InternationalShipment
    {


        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("---------- Sealed Customs Report ----------");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
        public PriorityInternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }
    }
}
