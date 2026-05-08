using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory;

namespace ProducingAPI.Configurations.EntityConfigs.Products.ProductInventory
{
    public class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
    {
        public void Configure(EntityTypeBuilder<Inventory> builder)
        {
            // Primary Key
            builder.HasKey(i => i.InventoryId);

            // Property Configurations
            builder.Property(i => i.CustomId)
                   .HasMaxLength(100); // Assuming CustomId is optional and has a maximum length

            builder.Property(i => i.Deleted)
                   .IsRequired(); // Assuming Deleted is mandatory

            builder.Property(i => i.LotNumber)
                   .HasMaxLength(50); // Assuming LotNumber is optional

            builder.Property(i => i.IsDepleted)
                   .IsRequired(); // Assuming IsDepleted is mandatory

            builder.Property(i => i.LotCode)
                   .HasMaxLength(100); // Assuming LotCode is optional

            builder.Property(i => i.LotLocation)
                   .HasMaxLength(100); // Assuming LotLocation is optional

            builder.Property(i => i.QualityCode)
                   .HasMaxLength(50); // Assuming QualityCode is optional

            // Foreign Key Configurations
            builder.HasOne(i => i.Customer)
                   .WithMany()
                   .HasForeignKey(i => i.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict); // Adjust delete behavior based on your requirements

            builder.HasOne(i => i.Location)
                   .WithMany()
                   .HasForeignKey(i => i.LocationId)
                   .OnDelete(DeleteBehavior.Restrict); // Adjust delete behavior based on your requirements

            builder.HasOne(i => i.Product)
                   .WithMany()
                   .HasForeignKey(i => i.ProductId)
                   .OnDelete(DeleteBehavior.Restrict); // Adjust delete behavior based on your requirements

            // Collection Configurations
            builder.HasMany(i => i.InventoryDates)
                   .WithOne(id => id.Inventory) // Explicitly maps back to Inventory
                   .HasForeignKey(id => id.InventoryId) // Explicitly defines InventoryId as the FK
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(i => i.Variants)
                   .WithOne(v => v.Inventory) // Explicitly maps back to Inventory in Variant
                   .HasForeignKey(v => v.InventoryId) // Explicitly defines InventoryId as the FK
                   .OnDelete(DeleteBehavior.Cascade); // Adjust delete behavior based on your needs

            builder.HasMany(i => i.HoldCodeVariants)
                   .WithOne(hcv => hcv.Inventory) // Maps back to Inventory in HoldCodeVariant
                   .HasForeignKey(hcv => hcv.InventoryId)
                   .OnDelete(DeleteBehavior.Restrict); // Adjust delete behavior as needed
        }
    }
}
