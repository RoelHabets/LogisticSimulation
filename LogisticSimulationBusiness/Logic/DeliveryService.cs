using LogisticSimulationAPI.DTO;
using LogisticSimulationBusiness.DTO;
using LogisticSimulationBusiness.Exceptions;
using LogisticSimulationData.DataAccess;
using LogisticSimulationData.Enums;
using LogisticSimulationData.Models;

namespace LogisticSimulationBusiness.Logic;

public class DeliveryService : IDeliveryService
{
    private readonly IDeliveryRepository _deliveryRepository;
    private readonly ITruckRepository _truckRepository ;
    
    public DeliveryService(IDeliveryRepository deliveryRepository, ITruckRepository truckRepository)
    {
        _deliveryRepository = deliveryRepository;
        _truckRepository = truckRepository;
    }

    public async Task<DeliveryDTO?> GetById(int id)
    {
        var delivery = await _deliveryRepository.GetById(id);

        if (delivery == null)
            return null;

        return new DeliveryDTO()
        {
            Id = delivery.Id,
            Origin = delivery.Origin,
            Destination = delivery.Destination,
            CargoAmount = delivery.CargoAmount,
            Status = delivery.Status,
        };
    }

    public async Task<List<DeliveryDTO>> GetAll()
    {
        var deliveries = await _deliveryRepository.GetAll();

        var deliveriesDTO = new List<DeliveryDTO>();
        foreach (var delivery in deliveries)
        {
            deliveriesDTO.Add(
                new DeliveryDTO()
                {
                    Id = delivery.Id,
                    Origin = delivery.Origin,
                    Destination = delivery.Destination,
                    CargoAmount = delivery.CargoAmount,
                    Status = delivery.Status,
                });
        }

        return deliveriesDTO;
    }

    public async Task<DeliveryDTO?> CreateDelivery(CreateDeliveryDTO newDelivery)
    {
        var toInsertDelivery = new Delivery(newDelivery.Origin, newDelivery.Destination, newDelivery.CargoAmount);
        var insertedDelivery = await _deliveryRepository.CreateDelivery(toInsertDelivery);
        if (insertedDelivery == null)
            return null;

        return new DeliveryDTO()
        {
            Id = insertedDelivery.Id,
            Origin = insertedDelivery.Origin,
            Destination = insertedDelivery.Destination,
            CargoAmount = insertedDelivery.CargoAmount,
            Status = insertedDelivery.Status,
        };
    }

    public async Task<DeliveryDTO?> AssignDeliveryToTruck(int deliveryId, int truckId)
    {
        var truck = await _truckRepository.GetById(truckId);
        var delivery = await _deliveryRepository.GetById(deliveryId);

        if (truck == null || delivery == null)
            return null;

        if (truck.Status != TruckStatus.Idle)
            throw new DeliveryAssignmentException("Truck needs to be in 'Idle' status to be assigned a delivery");

        if (delivery.Status != DeliveryStatus.Planned)
            throw new DeliveryAssignmentException("Delivery needs to be in 'Planned' status to be assigned.");
        
        var deliveryReturn = await _deliveryRepository.AssignDeliveryToTruck(delivery, truck);

        if (deliveryReturn == null)
            return null;
        
        return new DeliveryDTO()
        {
            Id = deliveryReturn.Id,
            Origin = deliveryReturn.Origin,
            Destination = deliveryReturn.Destination,
            CargoAmount = deliveryReturn.CargoAmount,
            Status = deliveryReturn.Status,
        };
    }
}