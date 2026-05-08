using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments
{
    public class ModeInfoConfiguration : IEntityTypeConfiguration<ModeInfo>
    {
        public void Configure(EntityTypeBuilder<ModeInfo> builder)
        {
            // Primary Key
            builder.HasKey(mi => mi.ModeInfoId);

            // Property Configurations
            builder.Property(mi => mi.SegmentId)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(mi => mi.ContainerNumber)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(mi => mi.BookingNumber)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(mi => mi.Mode)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(mi => mi.ServiceType)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(mi => mi.MasterBillOfLading)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(mi => mi.TotalLinearFeet)
                   .HasPrecision(18, 2)
                   .IsRequired(); // Assuming TotalLinearFeet is mandatory

            // Foreign Key Configurations
            builder.HasOne(mi => mi.SteamShipLine)
                   .WithMany()
                   .HasForeignKey(mi => mi.SteampShipLineId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            builder.HasOne(mi => mi.IntegrationMetadata)
                   .WithMany()
                   .HasForeignKey(mi => mi.IntegrationMetadataId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            builder.HasOne(mi => mi.PaymentTerm)
                   .WithMany()
                   .HasForeignKey(mi => mi.PaymentTermId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            builder.HasOne(mi => mi.TotalSegmentValue)
                   .WithMany()
                   .HasForeignKey(mi => mi.TotalSegmentValueId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            // Collection Configurations
            builder.HasMany(mi => mi.Holds)
                   .WithOne()
                   .OnDelete(DeleteBehavior.Cascade); // Assuming Holds are deleted with ModeInfo
        }
    }
}
