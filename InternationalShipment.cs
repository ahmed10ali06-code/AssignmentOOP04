using System;
using System.Collections.Generic;
using System.Text;
using AssignmentOOP04.interfaces;

namespace AssignmentOOP04
{
    internal class InternationalShipment : Shipment, ITrackable,IInsurable
    {
        private string destinationCountry;
        private decimal customsFee;
        public string DestinationCountry
        {
            get
            {
                return destinationCountry;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
            }

        }
        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }
            set
            {
                if (value >= 0)
                {
                    customsFee = value;
                }
            }

        }
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
            DeliveryAddress destination, string destinationCountry, decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CustomsFee = customsFee;
            DestinationCountry = destinationCountry;
        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;
        public override void PrintShipment()
        {
            Console.WriteLine($"TrackingCode:             {TrackingCode}");
            Console.WriteLine($"Description:              {Description}");
            Console.WriteLine($"Weight:                   {Weight}");
            Console.WriteLine($"DeliveryFee:              {DeliveryFee}");
            Console.WriteLine($"Destination:              {Destination.GetFullAddress()}");
            Console.WriteLine($"EstimatedCost:            {EstimatedCost}"); ;
            Console.WriteLine($"Destination Country:      {destinationCountry}"); ;
            Console.WriteLine($"Customs Fee:              {customsFee}"); ;
        }
        public virtual void GenerateCustomsReport()
        {

        }

        public string GetTrackingStatus()
        {

            return $"Shipment {TrackingCode} is been Delivered";
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }
}
