using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory;

namespace ProducingAPI.Configurations.EntityConfigs.Products.ProductInventory
{
    public class InventoryDateConfiguration : IEntityTypeConfiguration<InventoryDate>
    {
        public void Configure(EntityTypeBuilder<InventoryDate> builder)
        {
            // Primary Key
            builder.HasKey(id => id.InventoryDateId);

            // Property Configurations
            builder.Property(id => id.Type)
                   .IsRequired()  // Assuming Type is mandatory
                   .HasMaxLength(100); // Adjust length based on your requirements

            builder.Property(id => id.Value)
                   .IsRequired()  // Assuming Value is mandatory
                   .HasMaxLength(100); // Adjust length based on your requirements

            builder.Property(id => id.Deleted)
                   .IsRequired(); // Assuming Deleted is mandatory

            builder.HasOne(id => id.Inventory)
                   .WithMany(i => i.InventoryDates)
                   .HasForeignKey(id => id.InventoryId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
