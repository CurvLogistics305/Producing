using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Rejections;

namespace ProducingAPI.Configurations.EntityConfigs.Offers.Rejections
{
    public class RejectionReasonConfiguration : IEntityTypeConfiguration<RejectionReason>
    {
        public void Configure(EntityTypeBuilder<RejectionReason> builder)
        {
            // Configure the primary key
            builder.HasKey(rr => rr.RejectionReasonId);

            // Configure the Key property
            builder.Property(rr => rr.Key)
                .IsRequired()
                .HasMaxLength(100); // Optionally set a max length for Key

            // Configure the Value property
            builder.Property(rr => rr.Value)
                .IsRequired()
                .HasMaxLength(500); // Optionally set a max length for Value

            builder.HasOne(rr => rr.Rejection)
                .WithMany(r => r.Reasons)
                .HasForeignKey(rr => rr.RejectionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
