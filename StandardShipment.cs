using System;
using System.Collections.Generic;
using System.Text;
using AssignmentOOP04.interfaces;

namespace AssignmentOOP04
{
    internal class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public decimal CalculateInsurance()
        {
            return EstimatedCost*0.05m;
        }

        public string GetTrackingStatus()
        {

            return $" Shipment {TrackingCode} is ready";
        }
        

        public override void PrintShipment()
        {
            Console.WriteLine($"TrackingCode:       {TrackingCode}");
            Console.WriteLine($"Description:        {Description}");
            Console.WriteLine($"Weight:             {Weight}");
            Console.WriteLine($"DeliveryFee:        {DeliveryFee}");
            Console.WriteLine($"Destination:        {Destination.GetFullAddress()}");
            Console.WriteLine($"EstimatedCost:      {EstimatedCost}");
        }

    }
}
