using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments
{
    public class LastEtaDetailConfiguration : IEntityTypeConfiguration<LastEtaDetail>
    {
        public void Configure(EntityTypeBuilder<LastEtaDetail> builder)
        {
            // Primary Key
            builder.HasKey(led => led.LastEtaDetailId);

            // Foreign Key Configuration
            builder.HasOne(led => led.Gps)
                   .WithMany()
                   .HasForeignKey(led => led.GpsId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions
        }
    }
}
