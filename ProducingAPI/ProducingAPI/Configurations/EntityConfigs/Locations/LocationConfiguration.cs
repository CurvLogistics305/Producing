using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;

namespace ProducingAPI.Configurations.EntityConfigs.Locations
{
    public class LocationConfiguration : BaseEntityConfiguration<Location> //IEntityTypeConfiguration<Location>
    {
        public override void Configure(EntityTypeBuilder<Location> builder)
        {
            base.Configure(builder);
            // Primary Key
            builder.HasKey(l => l.LocationId);

            // Property Configurations
            builder.Property(l => l.Name)
                   .IsRequired()
                   .HasMaxLength(200); // Assuming Name is mandatory with a maximum length

            builder.Property(l => l.HoursOfOperation)
                   .HasMaxLength(200); // Optional with a maximum length

            builder.Property(l => l.ShippingHours)
                   .HasMaxLength(200); // Optional with a maximum length

            builder.Property(l => l.ReceivingHours)
                   .HasMaxLength(200); // Optional with a maximum length

            builder.Property(l => l.LoCode)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(l => l.SpecialInstructions)
                   .HasMaxLength(500); // Optional with a maximum length

            builder.Property(l => l.Directions)
                   .HasMaxLength(500); // Optional with a maximum length

            builder.Property(l => l.SchedulingInfo)
                   .HasMaxLength(500); // Optional with a maximum length

            builder.Property(l => l.LtlShipmentService)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(l => l.City)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(l => l.Lon)
                   .IsRequired()
                   .HasColumnType("decimal(11, 8)"); // Assuming Lon is required with decimal precision

            builder.Property(l => l.Lat)
                   .IsRequired()
                   .HasColumnType("decimal(11, 8)"); // Assuming Lat is required with decimal precision

            builder.Property(l => l.NextEta)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(l => l.NextEtaCalVal)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.HasOne(l => l.ContactInfo)
                   .WithMany()
                   .HasForeignKey(l => l.ContactInfoId)
                   .OnDelete(DeleteBehavior.SetNull); // Location can exist without a ContactInfo
        }
    }
}