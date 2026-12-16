using Assignment_OOP_3;
using System.Diagnostics.Contracts;

namespace Assignment_OOP_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //a) hiding unnecessary implementation details and exposing only the essential features of an object.
            //b) since it Hides unnecessary implementation details making it manage complexity of the code easier to maintain and develope
            #endregion
            #region Question 2
            //a) Abstract Class: Provides a common base with shared state and behavior for related classes.
            //Interface: Defines a contract that different classes agree to implement.
            //b) when you want to force multiple classes to make their own implementaiotn of each method and do not want them to share base class
            //c)can not inherit multiple abstract classes, yes it can implement multiple interfaces
            #endregion
            #region Practical
            StandardShipment standardShipment = new StandardShipment("SH001", "Laptop", 3m, 80m, default);
            ExpressShipment expressShipment = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, default, 30m);
            InternationalShipment internationalShipment = new InternationalShipment("SH003", "Television", 8m, 120m, default, "Germany", 100m);
            DeliveryCenter center = new DeliveryCenter();
            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);
            center.PrintAllShipments();
            center.PrintInsurancesCost();
            center.PrintTrackingStatuses();
            ITrackable[] shipments = { standardShipment, expressShipment, internationalShipment };
            foreach (ITrackable shipment in shipments)
            {
                shipment.GetTrackingStatus();
            }
            IInsurable[] InsurableShipments = { standardShipment, expressShipment, internationalShipment };
            foreach (IInsurable shipment in shipments)
            {
                Console.WriteLine($"{shipment.GetType().Name} {shipment.CalculateInsurance()}\n\n");
            }
            #endregion
        }
    }
}
