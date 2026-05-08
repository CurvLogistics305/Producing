using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments
{
    public class ShipmentAttributeConfiguration : IEntityTypeConfiguration<ShipmentAttribute>
    {
        public void Configure(EntityTypeBuilder<ShipmentAttribute> builder)
        {
            // Primary Key
            builder.HasKey(sa => sa.ShipmentAttributeId);

            // Foreign Key Configurations
            builder.HasOne(sa => sa.Arrival)
                   .WithMany()
                   .HasForeignKey(sa => sa.ArrivalShipmentDateId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            builder.HasOne(sa => sa.Departed)
                   .WithMany()
                   .HasForeignKey(sa => sa.DepartedShipmentDateId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions
        }
    }
}
