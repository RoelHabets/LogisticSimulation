using LogisticSimulationData.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LogisticSimulationData.Persistence.Configurations;

public class DeliveryConfiguration : IEntityTypeConfiguration<Delivery>
{
    public void Configure(EntityTypeBuilder<Delivery> builder)
    {
        builder.HasKey(d => d.Id);
        
        builder
            .Property(d => d.Id)
            .IsRequired()
            .UseIdentityColumn();

        builder
            .Property(d => d.Origin)
            .IsRequired()
            .HasMaxLength(10);
        
        builder
            .Property(d => d.Destination)
            .IsRequired()
            .HasMaxLength(10);

        builder
            .Property(d => d.CargoAmount)
            .IsRequired();

        builder
            .Property(d => d.Status)
            .IsRequired();
        
        builder
            .HasOne(d => d.Truck)
            .WithMany(t => t.Deliveries)
            .HasForeignKey(d => d.TruckId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
        
    }
}