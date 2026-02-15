using LogisticSimulationData.Enums;
using LogisticSimulationData.Models;
using LogisticSimulationData.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LogisticSimulationData.DataAccess;

public class DeliveryRepository : IDeliveryRepository
{
    private readonly LogisticContext _context;

    public DeliveryRepository(LogisticContext context)
    {
        _context = context;
    }

    public async Task<Delivery?> GetById(int id)
    {
        return await _context.Deliveries.FindAsync(id);
    }

    public async Task<List<Delivery>> GetAll()
    {
        return await _context.Deliveries.ToListAsync();
    }

    public async Task<Delivery?> CreateDelivery(Delivery newDelivery)
    {
        _context.Deliveries.Add(newDelivery);
        var inserts = await _context.SaveChangesAsync();
        
        if (inserts == 0)
            return null;

        return newDelivery;
    }

    public async Task<Delivery?> AssignDeliveryToTruck(Delivery delivery, Truck truck)
    {
        delivery.TruckId = truck.Id;
        delivery.Status = DeliveryStatus.Assigned;
        truck.Status = TruckStatus.Loading;

        await _context.SaveChangesAsync();

        return delivery;
    }
}