using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers.Quotes;

namespace ProducingAPI.Configurations.EntityConfigs.Offers.Quotes
{
    public class ReceiverQuoteConfiguration : IEntityTypeConfiguration<ReceiverQuote>
    {
        public void Configure(EntityTypeBuilder<ReceiverQuote> builder)
        {
            // Configure the primary key
            builder.HasKey(rq => rq.ReceiverQuoteId);

            // Configure the Amount property
            builder.Property(rq => rq.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)"); // Define the precision and scale for decimal

            // Configure the LastUpdatedOn property
            builder.Property(rq => rq.LastUpdatedOn)
                .IsRequired();

            // Configure the one-to-many relationship with CostLineItems
            builder.HasMany(rq => rq.CostLineItems)
                .WithOne() // Assuming CostLineItem doesn't have a reference back to ReceiverQuote
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete when ReceiverQuote is deleted

        }
    }
}
