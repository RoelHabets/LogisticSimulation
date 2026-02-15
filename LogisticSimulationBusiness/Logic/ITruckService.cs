using LogisticSimulationBusiness.DTO;

namespace LogisticSimulationBusiness.Logic;

public interface ITruckService
{
    Task<TruckDTO?> GetById(int id);
    Task<List<TruckDTO>> GetAllTrucks();
    Task<int> InsertSampleData();
}