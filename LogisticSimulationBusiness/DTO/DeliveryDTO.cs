using LogisticSimulationData.Enums;
using LogisticSimulationData.Models;

namespace LogisticSimulationBusiness.DTO;

public class DeliveryDTO
{
    public int Id { get; set;}
    public string Origin { get; set; }
    public string Destination { get; set; }
    public int CargoAmount { get; set; }
    public DeliveryStatus Status { get; set; }
}