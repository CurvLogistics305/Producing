using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments.Routes;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments.Routes
{
    public class RoutingSequenceConfiguration : IEntityTypeConfiguration<RoutingSequence>
    {
        public void Configure(EntityTypeBuilder<RoutingSequence> builder)
        {
            // Primary key
            builder.HasKey(rs => rs.RoutingSequenceId);

            // Property configurations
            builder.Property(rs => rs.RoutingSequenceType)
                   .IsRequired()
                   .HasMaxLength(100);  // Assuming a reasonable max length for the type

            builder.Property(rs => rs.Sequence)
                   .IsRequired();

            builder.Property(rs => rs.Rate)
                   .IsRequired();

            builder.Property(rs => rs.Duration)
                   .IsRequired();

            // Relationship with Carriers (One-to-Many)
            builder.HasMany(rs => rs.Carriers)
                   .WithOne()
                   .HasForeignKey("RoutingSequenceId")  // Assuming Carrier will have a foreign key to RoutingSequence
                   .OnDelete(DeleteBehavior.Restrict);

            // Relationship with Emails (One-to-Many)
            builder.HasMany(rs => rs.Emails)
                   .WithOne()
                   .HasForeignKey("RoutingSequenceId")  // Assuming Email will have a foreign key to RoutingSequence
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
