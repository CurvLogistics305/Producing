using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Rejections;

namespace ProducingAPI.Configurations.EntityConfigs.Offers.Rejections
{
    public class RejectionConfiguration : IEntityTypeConfiguration<Rejection>
    {
        public void Configure(EntityTypeBuilder<Rejection> builder)
        {
            // Configure the primary key
            builder.HasKey(r => r.RejectionId);

            // Configure the Message property
            builder.Property(r => r.Message)
                .IsRequired()
                .HasMaxLength(500); // Optionally set a max length for Message

            // Configure the one-to-many relationship with RejectionReason
            builder.HasMany(r => r.Reasons)
                .WithOne(rr => rr.Rejection)
                .HasForeignKey(rr => rr.RejectionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
