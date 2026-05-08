using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Routes
{
    public class FragmentDistanceConfiguration : IEntityTypeConfiguration<FragmentDistance>
    {
        public void Configure(EntityTypeBuilder<FragmentDistance> builder)
        {
            // Primary Key
            builder.HasKey(fd => fd.FragmentDistanceId);

            // Property Configurations
            builder.Property(fd => fd.Value)
                   .IsRequired(); // Assuming Value is mandatory

            builder.Property(fd => fd.Units)
                   .IsRequired()
                   .HasMaxLength(50); // Assuming Units is mandatory with a maximum length
        }
    }
}
