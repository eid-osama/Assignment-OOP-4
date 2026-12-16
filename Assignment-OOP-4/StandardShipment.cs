using Assignment_OOP_4;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_3
{
    public class StandardShipment : Shipment , IInsurable , ITrackable
    {
        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"insurance cost is {shipment.CalculateInsurance()}");
        }
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public override decimal EstimatedCost()
        {
             return DeliveryFee + (Weight * 5); 
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost() * 0.05m;
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready";
        }

        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : 
            base(trackingCode,description,weight,deliveryFee,destination)
        {

        }
    }
}
