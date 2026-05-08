using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;

namespace ProducingAPI.Configurations.EntityConfigs.Products.ProductPackages
{
    public class ProductDeliveryLocationConfiguration : IEntityTypeConfiguration<ProductDeliveryLocation>
    {
        public void Configure(EntityTypeBuilder<ProductDeliveryLocation> builder)
        {
            // Defining composite primary key
            builder.HasKey(pdl => new { pdl.ProductId, pdl.DeliveryLocationId });

            // Foreign key relationship with Product
            builder.HasOne(pdl => pdl.Product)
                .WithMany(p => p.ProductDeliveryLocations)  // Assuming Product has a collection of ProductDeliveryLocation
                .HasForeignKey(pdl => pdl.ProductId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if Product is deleted

            // Foreign key relationship with DeliveryLocation
            builder.HasOne(pdl => pdl.DeliveryLocation)
                .WithMany(dl => dl.ProductDeliveryLocations) // Assuming DeliveryLocation has a collection of ProductDeliveryLocation
                .HasForeignKey(pdl => pdl.DeliveryLocationId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if DeliveryLocation is deleted
        }
    }
}
