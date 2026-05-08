using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products.ProductInventory;

namespace ProducingAPI.Configurations.EntityConfigs.Products.ProductInventory
{
    public class HoldCodeConfiguration : IEntityTypeConfiguration<HoldCode>
    {
        public void Configure(EntityTypeBuilder<HoldCode> builder)
        {
            // Primary Key
            builder.HasKey(hc => hc.HoldCodeId);

            // Property Configurations
            builder.Property(hc => hc.Code)
                   .IsRequired()  // Assuming Code is mandatory
                   .HasMaxLength(50); // Adjust length based on your requirements

            builder.Property(hc => hc.Description)
                   .IsRequired()  // Assuming Description is mandatory
                   .HasMaxLength(200); // Adjust length based on your requirements
        }
    }
}
