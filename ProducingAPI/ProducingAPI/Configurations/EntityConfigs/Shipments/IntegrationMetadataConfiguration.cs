using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments
{
    public class IntegrationMetadataConfiguration : IEntityTypeConfiguration<IntegrationMetadata>
    {
        public void Configure(EntityTypeBuilder<IntegrationMetadata> builder)
        {
            // Primary Key
            builder.HasKey(im => im.IntegrationMetadataId);

            // Property Configurations
            builder.Property(im => im.Type)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(im => im.CurrentLocation)
                   .HasMaxLength(200); // Optional with a maximum length

            builder.Property(im => im.Status)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(im => im.YardLocation)
                   .HasMaxLength(200); // Optional with a maximum length

            builder.Property(im => im.ContainerTerminal)
                   .HasMaxLength(200); // Optional with a maximum length

            // Relationship Configurations for the collection of ShipmentDate
            builder.HasMany(im => im.IntegrationMetadataShipmentDates)
                   .WithOne(jt => jt.IntegrationMetadata)
                   .HasForeignKey(jt => jt.IntegrationMetadataId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(im => im.Destination)
                   .WithMany()
                   .HasForeignKey("DestinationId") // Assuming a foreign key property named "DestinationId"
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions
        }
    }
}
// Relationship Configurations
//builder.HasOne(im => im.ReportedAt)
//       .WithMany()
//       .HasForeignKey("ReportedAtId") // Assuming a foreign key property named "ReportedAtId"
//       .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

//builder.HasOne(im => im.EmptyReturnDate)
//       .WithMany()
//       .HasForeignKey("EmptyReturnDateId") // Assuming a foreign key property named "EmptyReturnDateId"
//       .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

//builder.HasOne(im => im.PerdiemStartDate)
//       .WithMany()
//       .HasForeignKey("PerdiemStartDateId") // Assuming a foreign key property named "PerdiemStartDateId"
//       .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

//builder.HasOne(im => im.FullOutgateDate)
//       .WithMany()
//       .HasForeignKey("FullOutgateDateId") // Assuming a foreign key property named "FullOutgateDateId"
//       .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

//builder.HasOne(im => im.CutoffDate)
//       .WithMany()
//       .HasForeignKey("CutoffDateId") // Assuming a foreign key property named "CutoffDateId"
//       .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

//builder.HasOne(im => im.LoadingDate)
//       .WithMany()
//       .HasForeignKey("LoadingDateId") // Assuming a foreign key property named "LoadingDateId"
//       .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

//builder.HasOne(im => im.EarliestReturnDate)
//       .WithMany()
//       .HasForeignKey("EarliestReturnDateId") // Assuming a foreign key property named "EarliestReturnDateId"
//       .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

//builder.HasOne(im => im.EmptyContainerPickup)
//       .WithMany()
//       .HasForeignKey("EmptyContainerPickupId") // Assuming a foreign key property named "EmptyContainerPickupId"
//       .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

//builder.HasOne(im => im.FullIngateDate)
//       .WithMany()
//       .HasForeignKey("FullIngateDateId") // Assuming a foreign key property named "FullIngateDateId"
//       .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions
