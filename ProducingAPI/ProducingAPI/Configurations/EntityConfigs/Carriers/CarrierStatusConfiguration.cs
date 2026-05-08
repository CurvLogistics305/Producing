using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;

namespace ProducingAPI.Configurations.EntityConfigs.Carriers
{
    public class CarrierStatusConfiguration : IEntityTypeConfiguration<CarrierStatus>
    {
        public void Configure(EntityTypeBuilder<CarrierStatus> builder)
        {
            // Primary Key
            builder.HasKey(cs => cs.CarrierStatusId);

            // Property Configurations
            builder.Property(cs => cs.Notes)
                   .HasMaxLength(500);

            builder.Property(cs => cs.StatusName)
                   .HasMaxLength(1000);
        }
    }
}
