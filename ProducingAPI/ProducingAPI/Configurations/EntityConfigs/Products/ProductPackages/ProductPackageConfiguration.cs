using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;

namespace ProducingAPI.Configurations.EntityConfigs.Products.ProductPackages
{
    public class ProductPackageConfiguration : IEntityTypeConfiguration<ProductPackage>
    {
        public void Configure(EntityTypeBuilder<ProductPackage> builder)
        {
            // Defining composite primary key
            builder.HasKey(pp => new { pp.ProductId, pp.PackageId });

            // Foreign key relationship with Product
            builder.HasOne(pp => pp.Product)
                .WithMany(p => p.ProductPackages) // Assuming Product has a collection of ProductPackages
                .HasForeignKey(pp => pp.ProductId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if Product is deleted

            // Foreign key relationship with Package
            builder.HasOne(pp => pp.Package)
                .WithMany(pkg => pkg.ProductPackages) // Assuming Package has a collection of ProductPackages
                .HasForeignKey(pp => pp.PackageId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if Package is deleted
        }
    }
}
