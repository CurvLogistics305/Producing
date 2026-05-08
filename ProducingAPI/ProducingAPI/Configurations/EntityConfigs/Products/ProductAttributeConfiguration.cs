using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Products;

namespace ProducingAPI.Configurations.EntityConfigs.Products
{
    public class ProductAttributeConfiguration : IEntityTypeConfiguration<ProductAttribute>
    {
        public void Configure(EntityTypeBuilder<ProductAttribute> builder)
        {
            // Composite primary key
            builder.HasKey(pa => new { pa.ProductId, pa.AttributeId });

            // Relationships
            builder.HasOne(pa => pa.Product)
                   .WithMany(p => p.ProductAttributes)
                   .HasForeignKey(pa => pa.ProductId);

            builder.HasOne(pa => pa.Attribute)
                   .WithMany(a => a.ProductAttributes)
                   .HasForeignKey(pa => pa.AttributeId);
        }
    }
}
