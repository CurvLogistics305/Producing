using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders.Flexes;

namespace ProducingAPI.Configurations.EntityConfigs.Orders.Flexes
{
    public class FlexAttributeConfiguration : IEntityTypeConfiguration<FlexAttribute>
    {
        public void Configure(EntityTypeBuilder<FlexAttribute> builder)
        {
            // Primary key
            builder.HasKey(fa => fa.FlexAttributeId);

            builder.Property(fa => fa.Type)
                    .IsRequired(); // Type is now mandatory to distinguish between Origin, Destination, etc.

            // Properties
            builder.Property(fa => fa.FlexAttributeId)
                   .IsRequired();

            builder.Property(fa => fa.Active)
                   .IsRequired();

            builder.Property(fa => fa.Value)
                   .IsRequired();

            // Relationship with Field (Many-to-One)
            builder.HasOne(fa => fa.Field)
                   .WithMany() // Assuming Field does not have a collection of FlexAttributes
                   .HasForeignKey(fa => fa.FieldId)
                   .OnDelete(DeleteBehavior.Restrict);  // Prevent deletion of Field if referenced

            // Relationship with Account (Many-to-One)
            builder.HasOne(fa => fa.Account)
                   .WithMany() // Assuming Account does not have a collection of FlexAttributes
                   .HasForeignKey(fa => fa.AccountId)
                   .OnDelete(DeleteBehavior.Restrict);  // Prevent deletion of Account if referenced

            builder.HasOne(fa => fa.Order)
               .WithMany(o => o.FlexAttributes)
               .HasForeignKey(fa => fa.OrderId)
               .OnDelete(DeleteBehavior.Restrict); // Prevent circular cascading deletes
        }
    }
}
