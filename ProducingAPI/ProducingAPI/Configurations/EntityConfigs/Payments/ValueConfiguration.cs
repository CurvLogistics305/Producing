using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Payments;

namespace ProducingAPI.Configurations.EntityConfigs.Payments
{
    public class ValueConfiguration : IEntityTypeConfiguration<Value>
    {
        public void Configure(EntityTypeBuilder<Value> builder)
        {
            // Configure the primary key
            builder.HasKey(v => v.ValueId);

            // Configure the Amount property
            builder.Property(v => v.Amount)
                .IsRequired()
                .HasColumnType("decimal(18,2)"); // Optionally define precision and scale for decimal

            // Configure the relationship with Currency
            builder.HasOne(v => v.Currency)
                .WithMany() // Assuming Currency has a one-to-many relationship with Value
                .HasForeignKey(v => v.CurrencyId)
                .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletes if a Currency is deleted
        }
    }
}
