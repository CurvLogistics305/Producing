using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Shipments;

namespace ProducingAPI.Configurations.EntityConfigs.Shipments
{
    public class HoldConfiguration : IEntityTypeConfiguration<Hold>
    {
        public void Configure(EntityTypeBuilder<Hold> builder)
        {
            // Primary Key
            builder.HasKey(h => h.HoldId);

            // Property Configurations
            builder.Property(h => h.HoldId)
                   .HasMaxLength(50); // Assuming HoldId is a string with a maximum length

            builder.Property(h => h.SourceId)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(h => h.AmountDue)
                   .IsRequired(); // Assuming AmountDue is mandatory

            builder.Property(h => h.Type)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(h => h.Category)
                   .HasMaxLength(50); // Optional with a maximum length

            builder.Property(h => h.Currency)
                   .HasMaxLength(10); // Optional with a maximum length

            // Relationship Configurations
            builder.HasOne(h => h.CreatedAt)
                   .WithMany()
                   .HasForeignKey("CreatedAtId") // Assuming a foreign key property named "CreatedAtId"
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions

            builder.HasOne(h => h.ResolvedAt)
                   .WithMany()
                   .HasForeignKey("ResolvedAtId") // Assuming a foreign key property named "ResolvedAtId"
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletions
        }
    }
}
