using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Loads;

namespace ProducingAPI.Configurations.EntityConfigs.Loads
{
    public class LoadConfiguration : IEntityTypeConfiguration<Load>
    {
        public void Configure(EntityTypeBuilder<Load> builder)
        {
            builder.HasOne(l => l.Customer)
                   .WithMany()
                   .HasForeignKey(l => l.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(l => l.Shipment)
                   .WithMany()
                   .HasForeignKey(l => l.ShipmentId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
