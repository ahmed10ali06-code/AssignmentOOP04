using AssignmentOOP04.interfaces;

namespace AssignmentOOP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryCenter center = new DeliveryCenter();
            center.CenterName = Console.ReadLine();
            #region StandarShipment
            Console.WriteLine("StandardShipment: ");
            Console.WriteLine("Tracking code: ");
            string trackingCode = Console.ReadLine();

            Console.WriteLine("Description: ");
            string description = Console.ReadLine();

            Console.WriteLine("Weight: ");
            decimal weight = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Delivery fee: ");
            decimal fee = decimal.Parse(Console.ReadLine());
            StandardShipment standard = new StandardShipment(trackingCode, description, weight,fee);


            #endregion
            Console.WriteLine("-----------------------");
            #region ExpressShipment
            Console.WriteLine("ExpressShipment");
            Console.WriteLine("Tracking code: ");
            string trackingCode2 = Console.ReadLine();

            Console.WriteLine("Description: ");
            string description2 = Console.ReadLine();

            Console.WriteLine("Weight: ");
            decimal weight2 = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Delivery fee: ");
            decimal fee2 = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Extra Fee: ");
            decimal ExFee = decimal.Parse(Console.ReadLine());
            ExpressShipment express = new ExpressShipment(trackingCode2, description2, weight2, fee2, ExFee)
            {

            };
            #endregion
            Console.WriteLine("-----------------------------");
            #region InternationalShipment
            Console.WriteLine("InternationalShipment");
            Console.WriteLine("Tracking code: ");
            string trackingCode3 = Console.ReadLine();

            Console.WriteLine("Description: ");
            string description3 = Console.ReadLine();

            Console.WriteLine("Weight: ");
            decimal weight3 = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Delivery fee: ");
            decimal fee3 = decimal.Parse(Console.ReadLine());

            Console.WriteLine("destinationCountry: ");
            string destinationCountry = Console.ReadLine();
            Console.WriteLine("customsFee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            InternationalShipment international = new InternationalShipment(trackingCode3, description3, weight3, fee3, destinationCountry, customsFee);
            #endregion
            Console.WriteLine("===========================");
            Console.WriteLine(center.CenterName);
            Console.WriteLine("===========================");
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            center.PrintAllShipments();
            #region print tracking status and  insurance cost
            center.PrintTrackingStatuses();
            Console.WriteLine("----------------------------------------");
            center.PrintCalculateInsurance();
            Console.WriteLine("----------------------------------------");
            #endregion
            #region 
            ITrackable[] trackables = { standard, express, international };

            foreach (ITrackable t in trackables)
            {
                Console.WriteLine(t.GetTrackingStatus());
            }
            Console.WriteLine("----------------------------------------");
            IInsurable[] insurables = { standard, express, international };
            foreach(IInsurable i in insurables)
            {
                Console.WriteLine($"Insurance: {i.CalculateInsurance()} EGP");
            }
            #endregion


        }


        #region Theoretical Questions
        #region Q1
        //A)Abstraction is hidding the Implementation and show only the essential feature and let the inherited class write the Implementation
        //B)is many classes have the same method but different Implementation we use abstraction to organize and reduce complexity, improve maintainbility, enhances security
        #endregion
        #region Q2
        // abstract use in inheritance because most of the class have the same method or behavior we can only use one abstract class  it can have fields and constructors it has normal
        //method or abstract method can use access modifier

        //interface it's a contract doesn't have the class can Implementation multiple interfaces, public by default
        //can't have constructor
        #endregion
        #endregion
    }
}
