using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Dates
{
    public class ShipmentEndDateConfiguration : IEntityTypeConfiguration<ShipmentEndDate>
    {
        public void Configure(EntityTypeBuilder<ShipmentEndDate> builder)
        {
            // Primary Key
            builder.HasKey(sed => sed.ShipmentEndDateId);

            // Property Configurations
            builder.Property(sed => sed.Flex)
                   .IsRequired(); // Assuming Flex is mandatory

            builder.Property(sed => sed.Date)
                   .IsRequired(); // Assuming Date is mandatory

            builder.Property(sed => sed.TimeZone)
                   .HasMaxLength(100) // Assuming TimeZone is optional with a maximum length
                   .IsRequired(false); // Optional
        }
    }
}
