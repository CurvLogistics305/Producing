using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory;

namespace ProducingAPI.Configurations.EntityConfigs.Products.ProductInventory
{
    public class VariantConfiguration : IEntityTypeConfiguration<Variant>
    {
        public void Configure(EntityTypeBuilder<Variant> builder)
        {
            // Primary Key
            builder.HasKey(v => v.VariantId);

            // Property Configurations
            builder.Property(v => v.Qty)
                   .IsRequired(); // Assuming Qty is mandatory

            builder.Property(v => v.Type)
                   .IsRequired()  // Assuming Type is mandatory
                   .HasMaxLength(100); // Adjust length based on your requirements

            builder.Property(v => v.QtyType)
                   .IsRequired()  // Assuming QtyType is mandatory
                   .HasMaxLength(100); // Adjust length based on your requirements

            builder.Property(v => v.Deleted)
                   .IsRequired(); // Assuming Deleted is mandatory

            builder.HasOne(v => v.Weight)
                    .WithMany()
                    .HasForeignKey(v => v.WeightId)
                    .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(v => v.Inventory)
                   .WithMany(i => i.Variants) // Maps to Inventory's Variants collection
                   .HasForeignKey(v => v.InventoryId) // Explicitly sets the FK
                   .OnDelete(DeleteBehavior.Cascade); // Adjust delete behavior if needed

            // Collection Configurations
            //builder.HasMany(v => v.QuantityUnits)
            //       .WithOne()
            //       .OnDelete(DeleteBehavior.Cascade); // Assuming QuantityUnits are deleted with the Variant

            //builder.HasMany(v => v.Weights)
            //       .WithOne()
            //       .OnDelete(DeleteBehavior.Cascade); // Assuming Weights are deleted with the Variant
        }
    }
}
