using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.PickUps;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.PickUps
{
    public class PickUpConfiguration : IEntityTypeConfiguration<PickUp>
    {
        public void Configure(EntityTypeBuilder<PickUp> builder)
        {
            // Configure the primary key
            builder.HasKey(p => p.PickUpId);

            // Configure the Location property
            //builder.Property(p => p.Location)
            //    .IsRequired()
            //    .HasMaxLength(200); // Optionally set a max length for Location

            builder.HasOne(p => p.Location)
                .WithMany() // No inverse navigation needed
                .HasForeignKey(p => p.LocationId)
                .OnDelete(DeleteBehavior.SetNull); // Keep deliveries if a location is deleted

            // Configure the PlannedDateTime property
            builder.Property(p => p.PlannedDateTime)
                .IsRequired(false); // Ensure PlannedDateTime is required

            // Configure the ActualArrival property
            builder.Property(p => p.ActualArrival)
                .IsRequired(false); // Optional field, since it represents actual arrival
        }
    }
}
