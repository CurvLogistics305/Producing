using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.Packages;

namespace ProducingAPI.Configurations.EntityConfigs.Products.ProductPackages
{
    public class PackageValueConfiguration : IEntityTypeConfiguration<PackageValue>
    {
        public void Configure(EntityTypeBuilder<PackageValue> builder)
        {
            // Primary Key
            builder.HasKey(pv => pv.PackageValueId);

            // Property Configurations
            builder.Property(pv => pv.Currency)
                   .IsRequired()  // Assuming Currency is mandatory
                   .HasMaxLength(3); // Assuming ISO 4217 currency codes, usually 3 characters long

            builder.Property(pv => pv.Amount)
                   .IsRequired(); // Assuming Amount is mandatory
        }
    }
}
