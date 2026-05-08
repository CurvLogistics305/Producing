using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Vehicle;

namespace ProducingAPI.Configurations.EntityConfigs.Assets.Vehicles
{
    public class VehicleInfoConfiguration : IEntityTypeConfiguration<VehicleInfo>
    {
        public void Configure(EntityTypeBuilder<VehicleInfo> builder)
        {
            // Primary Key
            builder.HasKey(v => v.VehicleInfoId);

            // Property Configurations
            builder.Property(v => v.Make)
                   .HasMaxLength(100); // Adjust length based on your requirements

            builder.Property(v => v.Model)
                   .HasMaxLength(100); // Adjust length based on your requirements

            builder.Property(v => v.Size)
                   .HasMaxLength(50); // Adjust length based on your requirements

            builder.Property(v => v.Class)
                   .HasMaxLength(50); // Adjust length based on your requirements

            builder.Property(v => v.Color)
                   .HasMaxLength(50); // Adjust length based on your requirements

            builder.Property(v => v.Weight)
                   .IsRequired(); // Assuming weight is mandatory, adjust as needed

            // Foreign Key Configuration for VIN
            builder.HasOne(v => v.VIN)
                   .WithMany()  // Assuming VIN does not have a collection of VehicleInfo
                   .HasForeignKey(v => v.VINId)
                   .OnDelete(DeleteBehavior.Restrict);  // Restrict deletion of VIN if referenced by VehicleInfo
        }
    }
}
