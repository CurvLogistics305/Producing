using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets;

namespace ProducingAPI.Configurations.EntityConfigs.Assets
{
    public class DeviceConfiguration : IEntityTypeConfiguration<Device>
    {
        public void Configure(EntityTypeBuilder<Device> builder)
        {
            // Primary Key
            builder.HasKey(d => d.DeviceId);

            // Property Configurations
            builder.Property(d => d.CustomId)
                   .HasMaxLength(100); // Adjust length based on your requirements

            builder.Property(d => d.CreatedOn)
                   .IsRequired();

            builder.Property(d => d.LastUpdatedOn)
                   .IsRequired();

            builder.Property(d => d.Deleted)
                   .IsRequired();
        }
    }
}
