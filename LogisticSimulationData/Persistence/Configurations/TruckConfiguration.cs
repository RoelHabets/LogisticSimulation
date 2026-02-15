using LogisticSimulationData.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticSimulationData.Persistence.Configurations;

public class TruckConfiguration : IEntityTypeConfiguration<Truck>
{
    public void Configure(EntityTypeBuilder<Truck> builder)
    {
        builder.HasKey(t => t.Id);
        
        builder
            .Property(t => t.Id)
            .IsRequired()
            .UseIdentityColumn();
        builder
            .Property(t => t.Status)
            .IsRequired();

        builder
            .Property(t => t.MaxCapacity)
            .IsRequired()
            .HasDefaultValue(24000);

        builder
            .Property(t => t.CurrentLoad)
            .IsRequired()
            .HasDefaultValue(0);
        
    }
}