using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Times;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Times
{
    public class ExpectedDwellTimeConfiguration : IEntityTypeConfiguration<ExpectedDwellTime>
    {
        public void Configure(EntityTypeBuilder<ExpectedDwellTime> builder)
        {
            // Primary Key
            builder.HasKey(edt => edt.ExpectedDwellTimeId);

            // Property Configurations
            builder.Property(edt => edt.Value)
                   .IsRequired(); // Assuming Value is mandatory

            builder.Property(edt => edt.Units)
                   .IsRequired()
                   .HasMaxLength(50); // Assuming Units is mandatory with a maximum length
        }
    }
}
