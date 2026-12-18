using System;
using System.Collections.Generic;
using System.Text;
using AssignmentOOP04.interfaces;

namespace AssignmentOOP04
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal extraFee;
        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }
            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
            }
        }
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal delivaryfee, DeliveryAddress destination, decimal extraFee) :
            base(trackingCode, description, weight, delivaryfee, destination)
        {
            ExtraFee = extraFee;
        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + extraFee;
        public override void PrintShipment()
        {
            Console.WriteLine($"TrackingCode:       {TrackingCode}");
            Console.WriteLine($"Description:        {Description}");
            Console.WriteLine($"Weight:             {Weight}");
            Console.WriteLine($"DeliveryFee:        {DeliveryFee}");
            Console.WriteLine($"Destination:        {Destination.GetFullAddress()}");
            Console.WriteLine($"EstimatedCost:      {EstimatedCost}");
            Console.WriteLine($"Extra Fee:      {extraFee}");
        }

        public string GetTrackingStatus()
        {

            return $" Shipment {TrackingCode} is Out for Delivery";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }
}
