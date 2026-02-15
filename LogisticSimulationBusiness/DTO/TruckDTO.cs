using LogisticSimulationData.Enums;
using LogisticSimulationData.Models;

namespace LogisticSimulationBusiness.DTO;

public class TruckDTO
{
    public int Id { get; set; }
    public TruckStatus Status { get; set; }
    public int MaxCapacity { get; } = 24000;
    public int CurrentLoad { get; set; } = 0;
    public List<DeliveryDTO> Deliveries { get; set; }
}