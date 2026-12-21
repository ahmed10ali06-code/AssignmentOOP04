using System;
using System.Collections.Generic;
using System.Text;
using AssignmentOOP04.interfaces;

namespace AssignmentOOP04
{
    internal class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee) : base(trackingCode, description, weight, deliveryFee )
        {

        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public decimal CalculateInsurance()
        {
            decimal Cost = EstimatedCost * 0.05m;

            return Cost;
        }

        public string GetTrackingStatus()
        {

            return $" Shipment {TrackingCode} is ready";
        }
        

        public override void PrintShipment()
        {
            Console.WriteLine($"TrackingCode:       {TrackingCode}");
            Console.WriteLine($"Description:        {Description}");
            Console.WriteLine($"EstimatedCost:      {EstimatedCost}");
        }

    }
}
