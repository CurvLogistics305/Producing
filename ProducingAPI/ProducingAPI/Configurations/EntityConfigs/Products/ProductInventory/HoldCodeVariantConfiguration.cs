using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory;

namespace ProducingAPI.Configurations.EntityConfigs.Products.ProductInventory
{
    public class HoldCodeVariantConfiguration : IEntityTypeConfiguration<HoldCodeVariant>
    {
        public void Configure(EntityTypeBuilder<HoldCodeVariant> builder)
        {
            // Primary Key
            builder.HasKey(hcv => hcv.HoldCodeVariantId);

            // Property Configurations
            builder.Property(hcv => hcv.Qty)
                   .IsRequired(); // Assuming Qty is mandatory

            // Foreign Key Configuration for HoldCode
            builder.HasOne(hcv => hcv.HoldCode)
                   .WithMany()
                   .HasForeignKey(hcv => hcv.HoldCodeId)
                   .OnDelete(DeleteBehavior.Restrict); // Adjust delete behavior based on your requirements

            // Collection Configurations
            builder.HasMany(hcv => hcv.QtyUnits)
                   .WithOne()
                   .OnDelete(DeleteBehavior.Cascade); // Assuming QtyUnits are deleted with the HoldCodeVariant

            builder.HasMany(hcv => hcv.Weights)
                   .WithOne()
                   .OnDelete(DeleteBehavior.Cascade); // Assuming Weights are deleted with the HoldCodeVariant

            builder.HasOne(hcv => hcv.Inventory)
                   .WithMany(i => i.HoldCodeVariants)
                   .HasForeignKey(hcv => hcv.InventoryId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
