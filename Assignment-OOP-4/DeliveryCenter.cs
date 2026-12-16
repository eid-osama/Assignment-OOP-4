
using Assignment_OOP_3;
using Assignment_OOP_4;

public class DeliveryCenter
{
    public string CenterName { get; set; }
    public Driver Driver { get; set; }

    private Shipment[] shipments = new Shipment[20];
    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < shipments.Length)
                return shipments[index];

            return default;
        }
        set
        {
            if (index >= 0 && index < shipments.Length)
                shipments[index] = value;
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null &&
                    shipment.TrackingCode == trackingCode)
                {
                    return shipment;
                }
            }

            return default;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] != null &&
                shipments[i].TrackingCode == trackingCode)
            {
                shipments[i] = null;
                return true;
            }
        }

        return false;
    }

    public void PrintAllShipments()
    {
        bool isFirst = true;
        foreach (Shipment shipment in shipments)
        {
            if (shipment == null)
                continue;

            if (!isFirst)
                Console.WriteLine("------------------------------------------\n\n");

            Console.WriteLine($"{shipment.GetType().Name}\n\n");
            shipment.PrintShipment();
            Console.WriteLine("\n\n");

            isFirst = false;
        }
    }
    public void PrintTrackingStatuses()
    {
        Console.WriteLine("Tracking Status");
        foreach (ITrackable shipment in shipments)
        {
            if (shipment == null)
                continue;

            Console.WriteLine($"{shipment.GetTrackingStatus()}\n\n");
        }
    }
    public void PrintInsurancesCost()
    {
        Console.WriteLine("Insurance");
        foreach (IInsurable shipment in shipments)
        {
            if (shipment == null)
                continue;

            Console.WriteLine($"{shipment.GetType().Name} {shipment.CalculateInsurance()}\n\n");
        }
    }
}
