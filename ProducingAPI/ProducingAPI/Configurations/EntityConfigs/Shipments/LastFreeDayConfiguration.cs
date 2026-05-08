using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments
{
    public class LastFreeDayConfiguration : IEntityTypeConfiguration<LastFreeDay>
    {
        public void Configure(EntityTypeBuilder<LastFreeDay> builder)
        {
            // Primary Key
            builder.HasKey(lfd => lfd.LastFreeDayId);

            // Property Configurations
            builder.Property(lfd => lfd.Date)
                   .IsRequired(); // Assuming Date is mandatory

            builder.Property(lfd => lfd.TimeZone)
                   .HasMaxLength(100) // Optional with a maximum length
                   .IsRequired(false); // Optional

            builder.Property(lfd => lfd.HasTime)
                   .IsRequired(); // Assuming HasTime is mandatory
        }
    }
}
