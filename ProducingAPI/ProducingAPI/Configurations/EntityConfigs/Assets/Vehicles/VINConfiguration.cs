using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Assets.Vehicle;

namespace ProducingAPI.Configurations.EntityConfigs.Assets.Vehicles
{
    public class VINConfiguration : IEntityTypeConfiguration<VIN>
    {
        public void Configure(EntityTypeBuilder<VIN> builder)
        {
            // Primary key
            builder.HasKey(v => v.VINId);

            // Property configurations
            builder.Property(v => v.VinNumber)
                   .IsRequired()
                   .HasMaxLength(17);  // VINs are typically 17 characters long

            builder.Property(v => v.Make)
                   .IsRequired()
                   .HasMaxLength(100);  // Assuming a max length for make

            builder.Property(v => v.Model)
                   .IsRequired()
                   .HasMaxLength(100);  // Assuming a max length for model

            builder.Property(v => v.Year)
                   .IsRequired();

            builder.HasMany(v => v.Measurements)
              .WithOne(m => m.VIN)
              .HasForeignKey(m => m.VINId)
              .OnDelete(DeleteBehavior.Cascade);  // Cascade delete so Measurements are deleted with VIN
            // Relationship with Length (Many-to-One)
            //builder.HasOne(v => v.Length)
            //       .WithMany()  // Assuming Measurement does not have a collection of VINs
            //       .HasForeignKey(v => v.LengthId)
            //       .OnDelete(DeleteBehavior.Cascade);  // Prevent deletion of Measurement if referenced by VIN

            //// Relationship with Width (Many-to-One)
            //builder.HasOne(v => v.Width)
            //       .WithMany()
            //       .HasForeignKey(v => v.WidthId)
            //       .OnDelete(DeleteBehavior.Cascade);

            //// Relationship with Height (Many-to-One)
            //builder.HasOne(v => v.Height)
            //       .WithMany()
            //       .HasForeignKey(v => v.HeightId)
            //       .OnDelete(DeleteBehavior.Cascade);

            //// Relationship with Wheelbase (Many-to-One)
            //builder.HasOne(v => v.Wheelbase)
            //       .WithMany()
            //       .HasForeignKey(v => v.WheelbaseId)
            //       .OnDelete(DeleteBehavior.Cascade);

            //// Relationship with Weight (Many-to-One)
            //builder.HasOne(v => v.Weight)
            //       .WithMany()
            //       .HasForeignKey(v => v.WeightId)
            //       .OnDelete(DeleteBehavior.Cascade);

            // Relationship with MonetaryValue (Many-to-One)
            builder.HasOne(v => v.MonetaryValue)
                   .WithMany()
                   .HasForeignKey(v => v.MonetaryValueId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
