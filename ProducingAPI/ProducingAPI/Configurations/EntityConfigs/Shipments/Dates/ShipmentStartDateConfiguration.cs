using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Dates
{
    public class ShipmentStartDateConfiguration : IEntityTypeConfiguration<ShipmentStartDate>
    {
        public void Configure(EntityTypeBuilder<ShipmentStartDate> builder)
        {
            // Primary Key
            builder.HasKey(sd => sd.ShipmentStartDateId);

            // Property Configurations
            builder.Property(sd => sd.Date)
                   .IsRequired(); // Assuming Date is mandatory

            builder.Property(sd => sd.TimeZone)
                   .HasMaxLength(100) // Assuming TimeZone is optional with a maximum length
                   .IsRequired(false); // Optional
        }
    }
}
