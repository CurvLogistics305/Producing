using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Products;

namespace ProducingAPI.Configurations.EntityConfigs.Products
{
    public class SpecialConditionConfiguration : IEntityTypeConfiguration<SpecialCondition>
    {
        public void Configure(EntityTypeBuilder<SpecialCondition> builder)
        {
            // Primary Key
            builder.HasKey(sc => sc.SpecialConditionId);

            // Property Configurations
            builder.Property(sc => sc.IsHazmat)
                   .IsRequired(); // Assuming IsHazmat is mandatory

            builder.Property(sc => sc.IsOdorSensitive)
                   .IsRequired(); // Assuming IsOdorSensitive is mandatory

            builder.Property(sc => sc.IsPerishable)
                   .IsRequired(); // Assuming IsPerishable is mandatory
        }
    }
}
