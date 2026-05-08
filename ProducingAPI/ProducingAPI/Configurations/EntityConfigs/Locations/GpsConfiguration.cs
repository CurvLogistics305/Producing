using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Locations;

namespace ProducingAPI.Configurations.EntityConfigs.Locations
{
    public class GpsConfiguration : IEntityTypeConfiguration<Gps>
    {
        public void Configure(EntityTypeBuilder<Gps> builder)
        {
            // Primary Key
            builder.HasKey(g => g.GpsId);
        }
    }
}
