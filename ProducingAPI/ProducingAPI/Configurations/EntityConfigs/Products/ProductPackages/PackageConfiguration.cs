using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductPackages;

namespace ProducingAPI.Configurations.EntityConfigs.Products.ProductPackages
{
    public class PackageConfiguration : IEntityTypeConfiguration<Package>
    {
        public void Configure(EntityTypeBuilder<Package> builder)
        {
            // Set primary key
            builder.HasKey(p => p.PackageId);

            // Property configurations
            builder.Property(p => p.Deleted)
                .IsRequired();

            builder.Property(p => p.Height)
                .IsRequired();

            builder.Property(p => p.Width)
                .IsRequired();

            builder.Property(p => p.Length)
                .IsRequired();

            builder.Property(p => p.Unit)
                .HasMaxLength(50);

            builder.Property(p => p.PackageUnit)
                .HasMaxLength(50);

            builder.Property(p => p.Qty)
                .IsRequired();

            builder.Property(p => p.Ti)
                .IsRequired();

            builder.Property(p => p.High)
                .IsRequired();

            builder.Property(p => p.IsBaseUnit)
                .IsRequired();

            builder.Property(p => p.IsStackable)
                .IsRequired();

            builder.Property(p => p.MaxStackCount)
                .IsRequired();

            builder.Property(p => p.Nmfc)
                .HasMaxLength(100);

            builder.Property(p => p.NmfcSub)
                .HasMaxLength(100);

            builder.Property(p => p.FreightClass)
                .HasMaxLength(50);

            // Foreign key relationship with PackageValue
            builder.HasOne(p => p.PackageValue)
                .WithMany()
                .HasForeignKey(p => p.PackageValueId)
                .OnDelete(DeleteBehavior.Restrict);

            // Foreign key relationship with Temperature
            builder.HasOne(p => p.TemperatureInstructions)
                .WithMany()
                .HasForeignKey(p => p.TemperatureId)
                .OnDelete(DeleteBehavior.Restrict);

            // Foreign key relationship with PackageVolume
            builder.HasOne(p => p.PackageVolume)
                .WithMany()
                .HasForeignKey(p => p.PackageVolumeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Collection configurations
            builder.HasMany(p => p.ProductDetails)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if Package is deleted

            builder.HasMany(p => p.Weights)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if Package is deleted

            builder.HasMany(p => p.ProductPackages)
                .WithOne(pp => pp.Package)
                .HasForeignKey(pp => pp.PackageId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete if Package is deleted
        }
    }
}
