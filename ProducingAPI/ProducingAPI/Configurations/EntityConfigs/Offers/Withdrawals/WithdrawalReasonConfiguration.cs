using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Withdrawals;

namespace ProducingAPI.Configurations.EntityConfigs.Offers.Withdrawals
{
    public class WithdrawalReasonConfiguration : IEntityTypeConfiguration<WithdrawalReason>
    {
        public void Configure(EntityTypeBuilder<WithdrawalReason> builder)
        {
            // Configure the primary key
            builder.HasKey(wr => wr.WithdrawalReasonId);

            // Configure the WithdrawalReasonId property as a string
            //builder.Property(wr => wr.WithdrawalReasonId)
            //    .IsRequired()
            //    .HasMaxLength(50); // Optionally set a max length for WithdrawalReasonId

            // Configure the Key property
            builder.Property(wr => wr.Key)
                .IsRequired()
                .HasMaxLength(100); // Optionally set a max length for Key

            // Configure the Value property
            builder.Property(wr => wr.Value)
                .IsRequired()
                .HasMaxLength(500); // Optionally set a max length for Value

            builder.HasOne(wr => wr.Withdrawal)
                .WithMany(w => w.Reasons)
                .HasForeignKey(wr => wr.WithdrawalId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
