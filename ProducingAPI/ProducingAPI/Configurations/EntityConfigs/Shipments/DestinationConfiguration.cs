using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments
{
    public class DestinationConfiguration : IEntityTypeConfiguration<Destination>
    {
        public void Configure(EntityTypeBuilder<Destination> builder)
        {
            // Configure the primary key
            builder.HasKey(d => d.DestinationId);

            // Configure the Name property
            builder.Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(100); // Optionally set a max length for Name

            // Configure the Location property
            builder.Property(d => d.Location)
                .HasMaxLength(200); // Optionally set a max length for Location

            // Configure the Timezone property
            builder.Property(d => d.TimeZone)
                .HasMaxLength(50); // Optionally set a max length for Timezone

            // Configure the relationship with LastFreeDay
            builder.HasOne(d => d.LastFreeDay)
                .WithMany() // Assuming LastFreeDay has a one-to-many relationship with Destination
                .HasForeignKey(d => d.LastFreeDayId)
                .OnDelete(DeleteBehavior.Cascade); // Set cascade delete behavior

            // Configure the relationship with ShipmentDate (Eta)
            builder.HasOne(d => d.Eta)
                .WithMany() // Assuming ShipmentDate has a one-to-many relationship with Destination
                .HasForeignKey(d => d.ShipmentDateId)
                .OnDelete(DeleteBehavior.Cascade); // Set cascade delete behavior

            // Configure the relationship with Address
            builder.HasOne(d => d.Address)
                .WithMany() // Assuming Address has a one-to-many relationship with Destination
                .HasForeignKey(d => d.AddressId)
                .OnDelete(DeleteBehavior.Cascade); // Set cascade delete behavior
        }
    }
}
