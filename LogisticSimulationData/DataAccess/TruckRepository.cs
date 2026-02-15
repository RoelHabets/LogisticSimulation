using LogisticSimulationData.Models;
using LogisticSimulationData.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LogisticSimulationData.DataAccess;

public class TruckRepository : ITruckRepository
{
    private readonly LogisticContext _context;

    public TruckRepository(LogisticContext context)
    {
        _context = context;
    }

    public async Task<Truck?> GetById(int id)
    {
        return await _context.Trucks
            .Include(t => t.Deliveries)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<List<Truck>> GetAll()
    {
        return await _context.Trucks.ToListAsync();
    }

    public async Task<int> InsertSampleData(List<Truck> trucks, List<Delivery> deliveries)
    {
        _context.Trucks.AddRange(trucks);
        _context.Deliveries.AddRange(deliveries);
        return await _context.SaveChangesAsync();
    }
    
}