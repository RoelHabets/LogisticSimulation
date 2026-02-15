using LogisticSimulationData.Models;

namespace LogisticSimulationData.DataAccess;

public interface ITruckRepository
{
    Task<Truck?> GetById(int id);
    Task<List<Truck>> GetAll();

    Task<int> InsertSampleData(List<Truck> trucks, List<Delivery> deliveries);
}