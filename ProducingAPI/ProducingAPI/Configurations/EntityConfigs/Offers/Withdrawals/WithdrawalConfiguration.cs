using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Withdrawals;

namespace ProducingAPI.Configurations.EntityConfigs.Offers.Withdrawals
{
    public class WithdrawalConfiguration : IEntityTypeConfiguration<Withdrawal>
    {
        public void Configure(EntityTypeBuilder<Withdrawal> builder)
        {
            // Configure the primary key
            builder.HasKey(w => w.WithdrawalId);

            // Configure the Message property
            builder.Property(w => w.Message)
                .IsRequired()
                .HasMaxLength(500); // Optionally set a max length for Message

            // Configure the one-to-many relationship with WithdrawalReason
            builder.HasMany(w => w.Reasons)
                .WithOne(wr => wr.Withdrawal)
                .HasForeignKey(wr => wr.WithdrawalId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
