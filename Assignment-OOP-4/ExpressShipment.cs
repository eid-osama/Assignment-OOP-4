using Assignment_OOP_4;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_OOP_3
{

    public class ExpressShipment : Shipment, IInsurable,ITrackable
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
                else
                    throw new ArgumentOutOfRangeException(
                        nameof(ExtraFee),
                        "Extra fee cannot be negative.");
            }
        }

        public override decimal EstimatedCost()
        {
            
                return DeliveryFee + (Weight * 5) + ExtraFee;
            
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Extra Fee: {ExtraFee}");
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

        public decimal CalculateInsurance()
        {
            return EstimatedCost() * 0.08m;
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered."; 
        }

        


        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
    }

}
