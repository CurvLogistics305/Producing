using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Packages;

namespace ProducingAPI.Configurations.EntityConfigs.Products.ProductPackages
{
    public class PackageVolumeConfiguration : IEntityTypeConfiguration<PackageVolume>
    {
        public void Configure(EntityTypeBuilder<PackageVolume> builder)
        {
            // Primary Key
            builder.HasKey(pv => pv.PackageVolumeId);

            // Property Configurations
            builder.Property(pv => pv.Amount)
                   .IsRequired(); // Assuming Amount is mandatory

            builder.Property(pv => pv.Unit)
                   .IsRequired()  // Assuming Unit is mandatory
                   .HasMaxLength(50); // Adjust length based on your requirements
        }
    }
}
