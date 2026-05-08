using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Quotes;

namespace ProducingAPI.Configurations.EntityConfigs.Offers.Quotes
{
    public class QuoteConfiguration : IEntityTypeConfiguration<Quote>
    {
        public void Configure(EntityTypeBuilder<Quote> builder)
        {
            // Configure the primary key
            builder.HasKey(q => q.QuoteId);

            // Configure the relationship to User via CreatedBy
            builder.Property(q => q.CreatedBy)
                .IsRequired();

            builder.HasOne(q => q.User)
                .WithMany() // Assuming the relationship to User is one-to-many
                .HasForeignKey(q => q.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict); // Define the delete behavior

            // Configure the relationship to OwnerRequest
            builder.HasOne(q => q.OwnerRequest)
                .WithMany() // Assuming the relationship to OwnerRequest is one-to-many
                .HasForeignKey(q => q.OwnerRequestId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete, if necessary

            // Configure the relationship to ReceiverQuote
            builder.HasOne(q => q.ReceiverQuote)
                .WithMany() // Assuming the relationship to ReceiverQuote is one-to-many
                .HasForeignKey(q => q.ReceiverQuoteId)
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete, if necessary
        }
    }
}
