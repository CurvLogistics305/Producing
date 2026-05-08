using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Times;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Times
{
    public class LayoverTimeConfiguration : IEntityTypeConfiguration<LayoverTime>
    {
        public void Configure(EntityTypeBuilder<LayoverTime> builder)
        {
            // Primary Key
            builder.HasKey(lt => lt.LayoverTimeId);

            // Property Configurations
            builder.Property(lt => lt.Value)
                   .IsRequired(); // Assuming Value is mandatory

            builder.Property(lt => lt.Units)
                   .IsRequired()
                   .HasMaxLength(50); // Assuming Units is mandatory with a maximum length
        }
    }
}
