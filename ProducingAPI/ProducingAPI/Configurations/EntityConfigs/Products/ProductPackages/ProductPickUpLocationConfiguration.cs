using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;

namespace ProducingAPI.Configurations.EntityConfigs.Products.ProductPackages
{
    public class ProductPickUpLocationConfiguration : IEntityTypeConfiguration<ProductPickUpLocation>
    {
        public void Configure(EntityTypeBuilder<ProductPickUpLocation> builder)
        {
            // Defining composite primary key
            builder.HasKey(ppl => new { ppl.ProductId, ppl.PickUpLocationId });

            // Foreign key relationship with Product
            builder.HasOne(ppl => ppl.Product)
                .WithMany(p => p.ProductPickUpLocations) // Assuming Product has a collection of ProductPickUpLocation
                .HasForeignKey(ppl => ppl.ProductId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if Product is deleted

            // Foreign key relationship with PickUpLocation
            builder.HasOne(ppl => ppl.PickUpLocation)
                .WithMany(pl => pl.ProductPickUpLocations) // Assuming PickUpLocation has a collection of ProductPickUpLocation
                .HasForeignKey(ppl => ppl.PickUpLocationId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if PickUpLocation is deleted
        }
    }
}
