using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments
{
    public class ShipmentLocationTrackingConfiguration : IEntityTypeConfiguration<ShipmentLocationTracking>
    {
        public void Configure(EntityTypeBuilder<ShipmentLocationTracking> builder)
        {
            // Property configurations
            builder.Property(slt => slt.Latitude)
                   .IsRequired();

            builder.Property(slt => slt.Longitude)
                   .IsRequired();

            builder.Property(slt => slt.PingDateTime)
                   .IsRequired();

            builder.Property(slt => slt.ProviderName)
                   .IsRequired()
                   .HasMaxLength(100);  // Assuming a reasonable max length for provider name

            builder.Property(slt => slt.TrackingIdentifierType)
                   .IsRequired()
                   .HasMaxLength(50);  // Assuming a reasonable max length for identifier type

            builder.Property(slt => slt.TrackingIdentifierValue)
                   .IsRequired()
                   .HasMaxLength(50);  // Assuming a reasonable max length for identifier value

            builder.Property(slt => slt.Speed)
                   .IsRequired();

            builder.Property(slt => slt.SpeedUOM)
                   .IsRequired()
                   .HasMaxLength(10);  // Assuming max length for speed unit of measurement

            builder.Property(slt => slt.Odometer)
                   .IsRequired();

            builder.Property(slt => slt.OdometerUOM)
                   .IsRequired()
                   .HasMaxLength(10);  // Assuming max length for odometer unit of measurement

            builder.Property(slt => slt.Temperature)
                   .IsRequired();

            builder.Property(slt => slt.TemperatureUOM)
                   .IsRequired()
                   .HasMaxLength(10);  // Assuming max length for temperature unit of measurement
        }
    }
}
