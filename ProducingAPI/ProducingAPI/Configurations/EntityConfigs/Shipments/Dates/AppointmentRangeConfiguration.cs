using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Dates;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Dates
{
    public class AppointmentRangeConfiguration : IEntityTypeConfiguration<AppointmentRange>
    {
        public void Configure(EntityTypeBuilder<AppointmentRange> builder)
        {
            // Primary Key
            builder.HasKey(ar => ar.AppointmentRangeId);

            // Foreign Key Configurations
            builder.HasOne(ar => ar.From)
                   .WithMany()
                   .HasForeignKey(ar => ar.FromShipmentDateId)
                   .OnDelete(DeleteBehavior.Restrict); 


            builder.HasOne(ar => ar.To)
                   .WithMany()
                   .HasForeignKey(ar => ar.ToShipmentDateId)
                   .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}
