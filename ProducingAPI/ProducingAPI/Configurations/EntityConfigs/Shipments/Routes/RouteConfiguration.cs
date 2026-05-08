using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Route = ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes.Route;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Routes
{
    public class RouteConfiguration : IEntityTypeConfiguration<Route>
    {
        public void Configure(EntityTypeBuilder<Route> builder)
        {
            // Primary Key
            builder.HasKey(r => r.RouteId);

            // Property Configurations
            builder.Property(r => r.GlobalLocationId)
                   .IsRequired(); // Assuming GlobalLocationId is mandatory

            builder.Property(r => r.StopType)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(r => r.Sequence)
                   .IsRequired(); // Assuming Sequence is mandatory

            builder.Property(r => r.State)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(r => r.AppointmentNo)
                   .HasMaxLength(100); // Optional with a maximum length

            // Foreign Key Configurations
            builder.HasOne(r => r.Address)
                   .WithMany()
                   .HasForeignKey(r => r.AddressId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(r => r.Appointment)
                   .WithMany()
                   .HasForeignKey(r => r.AppointmentId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(r => r.OriginalAppointment)
                   .WithMany()
                   .HasForeignKey(r => r.OriginalAppointmentId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(r => r.ShipmentAttribute)
                   .WithMany()
                   .HasForeignKey(r => r.ShipmentAttributeId)
                   .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}
