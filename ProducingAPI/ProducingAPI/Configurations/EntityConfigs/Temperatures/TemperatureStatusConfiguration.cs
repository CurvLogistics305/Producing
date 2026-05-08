using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Temperatures;

namespace ProducingAPI.Configurations.EntityConfigs.Temperatures
{
    public class TemperatureStatusConfiguration : IEntityTypeConfiguration<TemperatureStatus>
    {
        public void Configure(EntityTypeBuilder<TemperatureStatus> builder)
        {
            // Configure the primary key
            builder.HasKey(ts => ts.TemperatureStatusId);

            // Configure the Status property
            builder.Property(ts => ts.Status)
                .IsRequired()
                .HasMaxLength(100); // Optionally set a max length for Status
        }
    }
}
