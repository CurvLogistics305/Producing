using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets;

namespace ProducingAPI.Configurations.EntityConfigs.Assets
{
    public class LicenseConfiguration : IEntityTypeConfiguration<License>
    {
        public void Configure(EntityTypeBuilder<License> builder)
        {
            // Primary Key
            builder.HasKey(l => l.LicenseId);

            // Property Configurations
            builder.Property(l => l.Number)
                   .IsRequired()
                   .HasMaxLength(50); // Adjust length based on your requirements

            builder.Property(l => l.Country)
                   .IsRequired()
                   .HasMaxLength(50); // Adjust length based on your requirements

            builder.Property(l => l.State)
                   .HasMaxLength(50); // Adjust length based on your requirements
        }
    }
}
