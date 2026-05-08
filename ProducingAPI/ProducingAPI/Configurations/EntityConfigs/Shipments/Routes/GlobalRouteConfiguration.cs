using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Routes
{
    public class GlobalRouteConfiguration : IEntityTypeConfiguration<GlobalRoute>
    {
        public void Configure(EntityTypeBuilder<GlobalRoute> builder)
        {
            // Primary Key
            builder.HasKey(gr => gr.GlobalRouteId);

            // Property Configurations
            builder.Property(gr => gr.GlobalLocationId)
                   .IsRequired(); // Assuming GlobalLocationId is mandatory

            builder.Property(gr => gr.AppointmentNo)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(gr => gr.Name)
                   .HasMaxLength(200); // Optional with a maximum length

            builder.Property(gr => gr.SchedulingType)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(gr => gr.StopType)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(gr => gr.TimeZone)
                   .HasMaxLength(100); // Optional with a maximum length

            builder.Property(gr => gr.Locode)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(gr => gr.SegmentId)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(gr => gr.SegmentSequence)
                   .IsRequired(); // Assuming SegmentSequence is mandatory

            builder.Property(gr => gr.Sequence)
                   .IsRequired(); // Assuming Sequence is mandatory

            builder.Property(gr => gr.State)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(gr => gr.IsShipmentDwellTimeEdited)
                   .IsRequired(); // Assuming IsShipmentDwellTimeEdited is mandatory

            // Foreign Key Configurations
            builder.HasOne(gr => gr.Appointment)
                   .WithMany()
                   .HasForeignKey(gr => gr.AppointmentId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(gr => gr.ShipmentAttribute)
                   .WithMany()
                   .HasForeignKey(gr => gr.ShipmentAttributeId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(gr => gr.ExpectedDwellTime)
                   .WithMany()
                   .HasForeignKey(gr => gr.ExpectedDwellTimeId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(gr => gr.LayoverTime)
                   .WithMany()
                   .HasForeignKey(gr => gr.LayoverTimeId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(gr => gr.PlannedDate)
                   .WithMany()
                   .HasForeignKey(gr => gr.PlannedDateId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(gr => gr.OriginalAppointmentDate)
                   .WithMany()
                   .HasForeignKey(gr => gr.OriginalAppointmentDateId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(gr => gr.PlannedAppointmentDate)
                   .WithMany()
                   .HasForeignKey(gr => gr.PlannedAppointmentDateId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(gr => gr.Transportation)
                   .WithMany()
                   .HasForeignKey(gr => gr.TransportationId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(gr => gr.FragmentDistance)
                   .WithMany()
                   .HasForeignKey(gr => gr.FragmentDistanceId)
                   .OnDelete(DeleteBehavior.Restrict); 

            builder.HasOne(gr => gr.StopLevelFragmentDistance)
                   .WithMany()
                   .HasForeignKey(gr => gr.StopLevelFragmentDistanceId)
                   .OnDelete(DeleteBehavior.Restrict); 

            // Collection Configurations
            builder.HasMany(gr => gr.CustomerOrder)
                   .WithOne()
                   .OnDelete(DeleteBehavior.Cascade); // Assuming CustomerOrder is deleted with the GlobalRoute

            builder.HasMany(gr => gr.CarrierOrder)
                   .WithOne()
                   .OnDelete(DeleteBehavior.Cascade); // Assuming CarrierOrder is deleted with the GlobalRoute

            // Relationship for CustomerOrder
            builder.HasMany(gr => gr.CustomerOrder)
                   .WithOne(o => o.CustomerGlobalRoute) // Link to the CustomerGlobalRoute in Order
                   .HasForeignKey(o => o.CustomerGlobalRouteId)
                   .OnDelete(DeleteBehavior.Restrict); 

            // Relationship for CarrierOrder
            builder.HasMany(gr => gr.CarrierOrder)
                   .WithOne(o => o.CarrierGlobalRoute) // Link to the CarrierGlobalRoute in Order
                   .HasForeignKey(o => o.CarrierGlobalRouteId)
                   .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}
