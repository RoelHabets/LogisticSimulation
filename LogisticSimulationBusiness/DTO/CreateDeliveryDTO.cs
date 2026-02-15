namespace LogisticSimulationAPI.DTO;

public class CreateDeliveryDTO
{
    public string Origin { get; set; }
    public string Destination { get; set; }
    public int CargoAmount { get; set; }
}