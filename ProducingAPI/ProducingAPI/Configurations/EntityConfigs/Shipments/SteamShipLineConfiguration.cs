using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments
{
    public class SteamShipLineConfiguration : IEntityTypeConfiguration<SteamShipLine>
    {
        public void Configure(EntityTypeBuilder<SteamShipLine> builder)
        {
            // Primary Key
            builder.HasKey(ss => ss.SteamShipLineId);

            // Property Configurations
            builder.Property(ss => ss.Scac)
                   .HasMaxLength(10)  // Optional with a maximum length, typical SCAC codes are 2-4 characters long
                   .IsRequired(false); // Optional

            builder.Property(ss => ss.Name)
                   .HasMaxLength(100)  // Optional with a maximum length
                   .IsRequired(false); // Optional
        }
    }
}
