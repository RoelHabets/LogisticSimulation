using LogisticSimulationBusiness.DTO;
using LogisticSimulationData.DataAccess;
using LogisticSimulationData.Models;

namespace LogisticSimulationBusiness.Logic;

public class TruckService : ITruckService
{
    private readonly ITruckRepository _repository;

    public TruckService(ITruckRepository repository)
    {
        _repository = repository;
    }

    public async Task<TruckDTO?> GetById(int id)
    {
        var truck = await _repository.GetById(id);
        if (truck == null)
            return null;

        return new TruckDTO()
        {
            Id = truck.Id,
            CurrentLoad = truck.CurrentLoad,
            Deliveries = truck.Deliveries.Select(d => new DeliveryDTO
            {
                Id = d.Id,
                Origin = d.Origin,
                Destination = d.Destination,
                CargoAmount = d.CargoAmount,
                Status = d.Status
            }).ToList(),
            Status = truck.Status
        };
    }

    public async Task<List<TruckDTO>> GetAllTrucks()
    {
        var trucks = await _repository.GetAll();
        var truckDTOs = new List<TruckDTO>();
        foreach (var truck in trucks)
        {
            truckDTOs.Add(new TruckDTO()
            {
                Id = truck.Id,
                CurrentLoad = truck.CurrentLoad,
                Deliveries = truck.Deliveries.Select(d => new DeliveryDTO
                {
                    Id = d.Id,
                    Origin = d.Origin,
                    Destination = d.Destination,
                    CargoAmount = d.CargoAmount,
                    Status = d.Status
                }).ToList(),
                Status = truck.Status
            });
        }

        return truckDTOs;
    }

    public async Task<int> InsertSampleData()
    {
        var trucks = new List<Truck>()
        {
            new Truck(),
            new Truck(),
            new Truck(),
            new Truck(),
            new Truck(),
            new Truck(),
            new Truck(),
            new Truck(),
            new Truck(),
            new Truck(),
            new Truck(),
            new Truck(),
            new Truck(),
            new Truck(),
            new Truck(),
        };

        var deliveries = new List<Delivery>()
        {
            new Delivery("NL", "IT", 24000),
            new Delivery("DE", "FR", 18000),
            new Delivery("BE", "ES", 15000),
            new Delivery("PL", "NL", 12000),
            new Delivery("IT", "DE", 20000),
            new Delivery("FR", "PL", 9500),
            new Delivery("ES", "BE", 17500),
            new Delivery("SE", "NL", 8000),
            new Delivery("DK", "IT", 22000),
            new Delivery("NO", "DE", 14000),
            new Delivery("FI", "FR", 6000),
            new Delivery("CZ", "ES", 13000),
            new Delivery("AT", "PL", 17000),
            new Delivery("HU", "NL", 9000),
            new Delivery("PT", "DE", 21000),
            new Delivery("IE", "FR", 11000),
            new Delivery("RO", "IT", 16000),
            new Delivery("BG", "ES", 7000),
            new Delivery("HR", "BE", 12500),
            new Delivery("SK", "NL", 15500),
            new Delivery("SI", "DE", 5000),
            new Delivery("LT", "FR", 10000),
            new Delivery("LV", "IT", 13500),
            new Delivery("EE", "PL", 19000),
            new Delivery("GR", "NL", 14500),
            new Delivery("CH", "DE", 23000),
            new Delivery("LU", "FR", 4000),
            new Delivery("IS", "IT", 3000),
            new Delivery("MT", "ES", 2500),
            new Delivery("CY", "PL", 8500),
            new Delivery("NL", "BE", 22000),
            new Delivery("DE", "IT", 17500),
            new Delivery("FR", "NL", 19500),
            new Delivery("ES", "DE", 16500),
            new Delivery("PL", "FR", 14000),
            new Delivery("IT", "ES", 12000),
            new Delivery("BE", "NL", 9000),
            new Delivery("SE", "FI", 7500),
            new Delivery("DK", "NO", 6000),
            new Delivery("NO", "SE", 11000),
            new Delivery("FI", "DK", 13000),
            new Delivery("CZ", "AT", 15000),
            new Delivery("AT", "HU", 10000),
            new Delivery("HU", "RO", 18000),
            new Delivery("PT", "ES", 20000),
            new Delivery("IE", "NL", 9500),
            new Delivery("RO", "BG", 12500),
            new Delivery("BG", "GR", 10500),
            new Delivery("HR", "SI", 11500),
            new Delivery("SK", "CZ", 16000),
        };

        var inserts = await _repository.InsertSampleData(trucks, deliveries);
        return inserts;

    }
}