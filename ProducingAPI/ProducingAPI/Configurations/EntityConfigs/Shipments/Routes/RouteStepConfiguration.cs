using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Routes
{
    public class RouteStepConfiguration : IEntityTypeConfiguration<RouteStep>
    {
        public void Configure(EntityTypeBuilder<RouteStep> builder)
        {
            // Primary Key
            builder.HasKey(rs => rs.RouteStepId);

            // Property Configurations
            builder.Property(rs => rs.CountGeoWayPoints)
                   .IsRequired(); // Assuming CountGeoWayPoints is mandatory

            builder.Property(rs => rs.VisitedGeoWayPoints)
                   .HasMaxLength(500); // Optional with a maximum length

            builder.Property(rs => rs.StepsPolyline)
                   .HasMaxLength(1000); // Optional with a maximum length
        }
    }
}
