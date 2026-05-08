using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Deliveries;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Deliveries
{
    public class DeliveryDateConfiguration : IEntityTypeConfiguration<DeliveryDate>
    {
        public void Configure(EntityTypeBuilder<DeliveryDate> builder)
        {
            // Configure the primary key
            builder.HasKey(dd => dd.DeliveryDateId);

            // Configure the Date property
            builder.Property(dd => dd.Date)
                .IsRequired(); // Ensure Date is required

            // Configure the Timezone property
            builder.Property(dd => dd.TimeZone)
                .IsRequired()
                .HasMaxLength(50); // Optionally set a max length for Timezone

            // Configure the HasTime property
            builder.Property(dd => dd.HasTime)
                .IsRequired(); // Boolean values are required by default

            // Configure the relationship with Delivery
            builder.HasOne(dd => dd.Delivery)
                .WithMany() // Assuming Delivery has a one-to-many relationship with DeliveryDate
                .HasForeignKey(dd => dd.DeliveryId)
                .OnDelete(DeleteBehavior.Cascade); // Set cascade delete behavior
        }
    }
}
