using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.PickUps;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.PickUps
{
    public class PickUpDateConfiguration : IEntityTypeConfiguration<PickUpDate>
    {
        public void Configure(EntityTypeBuilder<PickUpDate> builder)
        {
            // Configure the primary key
            builder.HasKey(pd => pd.PickUpDateId);

            // Configure the Date property
            builder.Property(pd => pd.Date)
                .IsRequired(); // Ensure Date is required

            // Configure the Timezone property
            builder.Property(pd => pd.TimeZone)
                .IsRequired()
                .HasMaxLength(50); // Optionally set a max length for Timezone

            // Configure the HasTime property
            builder.Property(pd => pd.HasTime)
                .IsRequired(); // Boolean values are required by default

            // Configure the relationship with PickUp
            builder.HasOne(pd => pd.PickUp)
                .WithMany() // Assuming PickUp has a one-to-many relationship with PickUpDate
                .HasForeignKey(pd => pd.PickUpId)
                .OnDelete(DeleteBehavior.Cascade); // Set cascade delete behavior
        }
    }
}
