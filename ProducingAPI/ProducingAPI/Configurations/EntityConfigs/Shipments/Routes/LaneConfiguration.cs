using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Routes
{
    public class LaneConfiguration : IEntityTypeConfiguration<Lane>
    {
        public void Configure(EntityTypeBuilder<Lane> builder)
        {
            // Primary Key
            builder.HasKey(l => l.LaneId);

            // Property Configurations
            builder.Property(l => l.Start)
                   .IsRequired()
                   .HasMaxLength(200); // Assuming Start is mandatory with a maximum length

            builder.Property(l => l.End)
                   .IsRequired()
                   .HasMaxLength(200); // Assuming End is mandatory with a maximum length
        }
    }
}
