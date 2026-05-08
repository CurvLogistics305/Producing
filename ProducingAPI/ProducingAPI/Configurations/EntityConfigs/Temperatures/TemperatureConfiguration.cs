using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Temperatures;

namespace ProducingAPI.Configurations.EntityConfigs.Temperatures
{
    public class TemperatureConfiguration : IEntityTypeConfiguration<Temperature>
    {
        public void Configure(EntityTypeBuilder<Temperature> builder)
        {
            builder.HasOne(t => t.TemperatureStatus)
                   .WithMany()
                   .HasForeignKey(t => t.TemperatureStatusId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(t => t.Temp)
                   .HasColumnType("decimal(18,2)");
        }
    }
}
