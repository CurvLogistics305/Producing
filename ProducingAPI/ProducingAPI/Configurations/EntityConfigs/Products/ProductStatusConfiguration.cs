using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;

namespace ProducingAPI.Configurations.EntityConfigs.Products
{
    public class ProductStatusConfiguration : IEntityTypeConfiguration<ProductStatus>
    {
        public void Configure(EntityTypeBuilder<ProductStatus> builder)
        {
            // Primary Key
            builder.HasKey(ps => ps.ProductStatusId);

            // Property Configurations
            builder.Property(ps => ps.Notes)
                   .IsRequired(false)  // Assuming Notes is optional
                   .HasMaxLength(500); // Adjust length based on your requirements

            builder.Property(ps => ps.StatusName)
                   .IsRequired()  // Assuming Description is mandatory
                   .HasMaxLength(200); // Adjust length based on your requirements
        }
    }
}
