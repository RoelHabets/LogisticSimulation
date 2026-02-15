using LogisticSimulationData.Models;

namespace LogisticSimulationData.DataAccess;

public interface IDeliveryRepository
{
    Task<Delivery?> GetById(int id);
    Task<List<Delivery>> GetAll();
    Task<Delivery?> CreateDelivery(Delivery newDelivery);
    Task<Delivery?> AssignDeliveryToTruck(Delivery delivery, Truck truck);
}