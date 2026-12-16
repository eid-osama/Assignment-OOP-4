using Assignment_OOP_4;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_3
{
    public class InternationalShipment : Shipment, IInsurable, ITrackable
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
                else
                    throw new ArgumentException(
                        "Destination country cannot be empty or whitespace.");
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
                else
                    throw new ArgumentOutOfRangeException(
                        nameof(CustomsFee),
                        "Customs fee cannot be negative.");
            }
        }

        public override decimal EstimatedCost()
        {
                return DeliveryFee + (Weight * 5) + CustomsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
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
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"----------Custom Report------------");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost() * 0.12m;
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
    }
}
