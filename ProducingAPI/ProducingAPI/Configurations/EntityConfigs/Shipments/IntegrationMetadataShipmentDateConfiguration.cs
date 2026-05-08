using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments
{
    public class IntegrationMetadataShipmentDateConfiguration : IEntityTypeConfiguration<IntegrationMetadataShipmentDate>
    {
        public void Configure(EntityTypeBuilder<IntegrationMetadataShipmentDate> builder)
        {
            builder.HasKey(jt => new { jt.IntegrationMetadataId, jt.ShipmentDateId });

            builder.HasOne(jt => jt.IntegrationMetadata)
                   .WithMany(im => im.IntegrationMetadataShipmentDates)
                   .HasForeignKey(jt => jt.IntegrationMetadataId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(jt => jt.ShipmentDate)
                   .WithMany(sd => sd.IntegrationMetadataShipmentDates)
                   .HasForeignKey(jt => jt.ShipmentDateId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
