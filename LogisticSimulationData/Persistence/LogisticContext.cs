using LogisticSimulationData.Models;
using Microsoft.EntityFrameworkCore;

namespace LogisticSimulationData.Persistence;

public class LogisticContext : DbContext
{
    public LogisticContext(DbContextOptions<LogisticContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LogisticContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public DbSet<Truck> Trucks { get; set; }
    public DbSet<Delivery> Deliveries { get; set; }
    
}