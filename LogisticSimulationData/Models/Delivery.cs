using LogisticSimulationData.Enums;

namespace LogisticSimulationData.Models;

public class Delivery
{
    public int Id { get; private set;}
    public string Origin { get; set; } = "";
    public string Destination { get; set; } = "";
    public int CargoAmount { get; set; }
    public DeliveryStatus Status { get; set; }
    public int? TruckId { get; set; }
    public Truck? Truck { get; set; }

    public Delivery(string origin, string destination, int cargoAmount)
    {
        Origin = origin;
        Destination = destination;
        CargoAmount = cargoAmount;
    }
    
}