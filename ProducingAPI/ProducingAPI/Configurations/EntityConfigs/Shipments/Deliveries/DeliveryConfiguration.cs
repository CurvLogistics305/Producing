using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Deliveries;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Deliveries
{
    public class DeliveryConfiguration : IEntityTypeConfiguration<Delivery>
    {
        public void Configure(EntityTypeBuilder<Delivery> builder)
        {
            // Configure the primary key
            builder.HasKey(d => d.DeliveryId);

            // Configure the Location property
            //builder.Property(d => d.Location)
            //    .IsRequired()
            //    .HasMaxLength(200); // Optionally set a max length for Location

            builder.HasOne(d => d.Location)
                .WithMany() // No inverse navigation needed
                .HasForeignKey(d => d.LocationId)
                .OnDelete(DeleteBehavior.SetNull); // Keep deliveries if a location is deleted

            // Configure the PlannedDateTime property
            builder.Property(d => d.PlannedDateTime)
                .IsRequired(false); // Ensure PlannedDateTime is required

            // Configure the ActualArrival property
            builder.Property(d => d.ActualArrival)
                .IsRequired(false); // Optional field, since it represents actual arrival
        }
    }
}
