using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Dates
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            // Primary Key
            builder.HasKey(a => a.AppointmentId);

            //builder.HasOne(a => a.AppointmentAttribute)
            //       .WithMany()
            //       .HasForeignKey(o => o.AppointmentAttributeId)
            //       .OnDelete(DeleteBehavior.Cascade); 
        }
    }
}
