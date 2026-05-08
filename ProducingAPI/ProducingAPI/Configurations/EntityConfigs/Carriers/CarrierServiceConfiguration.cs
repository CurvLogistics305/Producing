using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;

namespace ProducingAPI.Configurations.EntityConfigs.Carriers
{
    public class CarrierServiceConfiguration : IEntityTypeConfiguration<CarrierService>
    {
        public void Configure(EntityTypeBuilder<CarrierService> builder)
        {
            // Primary Key
            builder.HasKey(s => s.ServiceId);

            // Property Configurations
            builder.Property(s => s.ServiceCode)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(s => s.Deleted)
                   .IsRequired();
        }
    }
}
