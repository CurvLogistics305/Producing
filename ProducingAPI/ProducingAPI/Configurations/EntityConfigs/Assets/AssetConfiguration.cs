using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets;

namespace ProducingAPI.Configurations.EntityConfigs.Assets
{
    public class AssetConfiguration : IEntityTypeConfiguration<Asset>
    {
        public void Configure(EntityTypeBuilder<Asset> builder)
        {
            // Primary Key
            builder.HasKey(a => a.AssetId);

            // Property Configurations
            builder.Property(a => a.Name)
                   .IsRequired()
                   .HasMaxLength(200); // Adjust as necessary

            builder.Property(a => a.CustomId)
                   .HasMaxLength(100); // Adjust as necessary

            builder.Property(a => a.VIN)
                   .HasMaxLength(50); // Adjust as necessary

            builder.Property(a => a.Description)
                   .HasMaxLength(500); // Adjust as necessary

            builder.Property(a => a.AssetNumber)
                   .HasMaxLength(50); // Adjust as necessary

            builder.Property(a => a.AssetType)
                   .HasMaxLength(100); // Adjust as necessary

            builder.Property(a => a.AvailabilityStatus)
                   .HasMaxLength(100); // Adjust as necessary

            builder.Property(a => a.Ownership)
                   .HasMaxLength(100); // Adjust as necessary

            builder.Property(a => a.Provider)
                   .HasMaxLength(100); // Adjust as necessary

            builder.Property(a => a.Mode)
                   .HasMaxLength(100); // Adjust as necessary

            builder.Property(a => a.MMSI)
                   .HasMaxLength(100); // Adjust as necessary

            builder.Property(a => a.IMO)
                   .HasMaxLength(100); // Adjust as necessary

            builder.Property(a => a.VesselName)
                   .HasMaxLength(200); // Adjust as necessary

            builder.Property(a => a.MBL)
                   .HasMaxLength(100); // Adjust as necessary

            builder.Property(a => a.ContainerNumber)
                   .HasMaxLength(100); // Adjust as necessary

            // Configuring Relationships

            builder.HasOne(a => a.Shipment)
                   .WithMany()
                   .HasForeignKey(a => a.ShipmentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.License)
                   .WithMany()
                   .HasForeignKey(a => a.LicenseId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Equipment)
                   .WithMany()
                   .HasForeignKey(a => a.EquipmentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Account)
                   .WithMany()
                   .HasForeignKey(a => a.AccountId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.MovementStatus)
                   .WithMany()
                   .HasForeignKey(a => a.MovementStatusId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.VehicleInfo)
                   .WithMany()
                   .HasForeignKey(a => a.VehicleInfoId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Tracking)
                   .WithMany()
                   .HasForeignKey(a => a.TrackingId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Configuring Devices Relationship
            builder.HasMany(a => a.Devices)
                   .WithOne()
                   .HasForeignKey("AssetId")
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
