using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Drivers;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Drivers
{
    public class InvitationConfiguration : IEntityTypeConfiguration<Invitation>
    {
        public void Configure(EntityTypeBuilder<Invitation> builder)
        {
            // Primary Key
            builder.HasKey(i => i.InvitationId);

            // Property Configurations
            builder.Property(i => i.Status)
                   .HasMaxLength(100); // Assuming Status is optional with a maximum length

            builder.Property(i => i.SentTime)
                   .IsRequired(); // Assuming SentTime is mandatory
        }
    }
}
