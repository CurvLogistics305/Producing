using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Dates
{
    public class AppointmentAttributeConfiguration : IEntityTypeConfiguration<AppointmentAttribute>
    {
        public void Configure(EntityTypeBuilder<AppointmentAttribute> builder)
        {
            // Primary key
            builder.HasKey(aa => aa.AppointmentAttributeId);

            // Property configurations
            //builder.Property(aa => aa.EquipmentId)
            //       .IsRequired()
            //       .HasMaxLength(100);  // Assuming a reasonable length constraint for EquipmentId

            builder.Property(aa => aa.TypeInfo)
                   .IsRequired()
                   .HasMaxLength(100);  // Assuming constraints

            builder.Property(aa => aa.ServiceType)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(aa => aa.TrailerType)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasOne(aa => aa.Equipment)
                   .WithMany()  // Assuming Carrier doesn't have a collection of AppointmentAttributes
                   .HasForeignKey(aa => aa.EquipmentId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relationship with Carrier (Many-to-One)
            builder.HasOne(aa => aa.Carrier)
                   .WithMany()  // Assuming Carrier doesn't have a collection of AppointmentAttributes
                   .HasForeignKey(aa => aa.CarrierId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relationship with Direction (Many-to-One)
            builder.HasOne(aa => aa.Direction)
                   .WithMany()  // Assuming Direction doesn't have a collection of AppointmentAttributes
                   .HasForeignKey(aa => aa.DirectionId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Relationship with Notes (One-to-Many)
            builder.HasMany(aa => aa.Notes)
                   .WithOne()
                   .HasForeignKey("AppointmentAttributeId")
                   .OnDelete(DeleteBehavior.Restrict);

            // Relationship with AppointmentServices (One-to-Many)
            builder.HasMany(aa => aa.AppointmentServices)
                   .WithOne()
                   .HasForeignKey("AppointmentAttributeId")
                   .OnDelete(DeleteBehavior.Restrict);

            // Relationship with People (One-to-Many)
            builder.HasMany(aa => aa.People)
                   .WithOne()
                   .HasForeignKey("AppointmentAttributeId")
                   .OnDelete(DeleteBehavior.Restrict);  // Assuming people are users that shouldn't be deleted

            // Relationship with Orders (One-to-Many)
            builder.HasMany(aa => aa.Orders)
                   .WithOne()
                   .HasForeignKey("AppointmentAttributeId")
                   .OnDelete(DeleteBehavior.Restrict);  // Orders associated with this appointment will be deleted
        }
    }
}
