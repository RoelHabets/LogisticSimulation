using LogisticSimulationData.Enums;

namespace LogisticSimulationData.Models;

public class Truck
{
    public int Id { get; private set; }
    public TruckStatus Status { get; set; }
    public int MaxCapacity { get; } = 24000;
    public int CurrentLoad { get; set; } = 0;
    public List<Delivery> Deliveries { get; private set; }
    
}