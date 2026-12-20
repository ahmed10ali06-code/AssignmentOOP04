using System;
using System.Collections.Generic;
using System.Text;
using AssignmentOOP04.interfaces;

namespace AssignmentOOP04
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable trackable)
        {
            Console.WriteLine(trackable.GetTrackingStatus());

        }
        public void PrintInsurance(IInsurable insurable)
        {
            Console.WriteLine(insurable.CalculateInsurance()); 

        }
    }
}
