using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;

namespace ProducingAPI.Configurations.EntityConfigs.Products.ProductPackages
{
    public class TraceabilityConfiguration : IEntityTypeConfiguration<Traceability>
    {
        public void Configure(EntityTypeBuilder<Traceability> builder)
        {
            // Primary Key
            builder.HasKey(t => t.TraceabilityId);

            // Property Configurations
            builder.Property(t => t.BaseIdName)
                   .IsRequired()  // Assuming BaseIdName is mandatory
                   .HasMaxLength(100); // Adjust length based on your requirements

            builder.Property(t => t.AltBaseIdName)
                   .HasMaxLength(100); // Assuming AltBaseIdName is optional

            builder.Property(t => t.SecondaryIdName)
                   .IsRequired()  // Assuming SecondaryIdName is mandatory
                   .HasMaxLength(100); // Adjust length based on your requirements

            builder.Property(t => t.AltSecondaryIdName)
                   .HasMaxLength(100); // Assuming AltSecondaryIdName is optional

            builder.Property(t => t.TertiaryIdName)
                   .IsRequired()  // Assuming TertiaryIdName is mandatory
                   .HasMaxLength(100); // Adjust length based on your requirements

            builder.Property(t => t.AltTertiaryIdName)
                   .HasMaxLength(100); // Assuming AltTertiaryIdName is optional
        }
    }
}
