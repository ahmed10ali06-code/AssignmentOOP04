using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOOP04
{
    internal abstract class Shipment
    {

        #region Q2 Practical
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {

                    trackingCode = value;
                }

            }
        }
        public string Description
        {
            get
            {
                return description;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {

                    description = value;
                }

            }
        }
        public decimal Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }


            }
        }
        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }


            }
        }

        public abstract decimal EstimatedCost
        {
            get; 
        }

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
        }
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee  )
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;

        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryFee = newFee;

            }


        }
        public abstract void PrintShipment();
        public decimal updateWeight(decimal weightUpdate)
        {
            if (weightUpdate <= 0)
            {
                return weight;
            }
            else
            {
                weight = weightUpdate;
                return weight;
            }
        }
        public decimal updateWeight(decimal weightUpdate, decimal extraPackingWeight)
        {
            if (weightUpdate > 0 && extraPackingWeight > 0)
            {
                weight = weightUpdate + extraPackingWeight;
                return weight;
            }
            else return weight;
        }
        #endregion

    }
}
