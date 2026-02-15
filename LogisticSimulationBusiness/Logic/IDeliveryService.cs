using LogisticSimulationAPI.DTO;
using LogisticSimulationBusiness.DTO;

namespace LogisticSimulationBusiness.Logic;

public interface IDeliveryService
{
    Task<DeliveryDTO?> GetById(int id);
    Task<List<DeliveryDTO>> GetAll();
    Task<DeliveryDTO?> CreateDelivery(CreateDeliveryDTO newDelivery);
    Task<DeliveryDTO?> AssignDeliveryToTruck(int deliveryId, int truckId);
}