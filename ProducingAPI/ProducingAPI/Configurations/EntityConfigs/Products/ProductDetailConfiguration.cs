using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;

namespace ProducingAPI.Configurations.EntityConfigs.Products
{
    public class ProductDetailConfiguration : IEntityTypeConfiguration<ProductDetail>
    {
        public void Configure(EntityTypeBuilder<ProductDetail> builder)
        {
            // Primary Key
            builder.HasKey(pd => pd.ProductDetailId);

            // Property Configurations
            builder.Property(pd => pd.DetailType)
                   .IsRequired()  // Assuming DetailType is mandatory
                   .HasMaxLength(100); // Adjust length based on your requirements

            builder.Property(pd => pd.Value)
                   .IsRequired()  // Assuming Value is mandatory
                   .HasMaxLength(500); // Adjust length based on your requirements

            builder.HasOne(p => p.Product)
                    .WithMany(p => p.ProductDetails)
                    .HasForeignKey(p => p.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
