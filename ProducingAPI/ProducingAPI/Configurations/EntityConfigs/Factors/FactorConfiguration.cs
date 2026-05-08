using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Factors;

namespace ProducingAPI.Configurations.EntityConfigs.Factors
{
    public class FactorConfiguration : IEntityTypeConfiguration<Factor>
    {
        public void Configure(EntityTypeBuilder<Factor> builder)
        {
            // Primary Key
            builder.HasKey(f => f.FactorId);

            // Property Configurations
            builder.Property(f => f.Name)
                   .IsRequired()
                   .HasMaxLength(200); // Adjust as necessary

            // Configuring Status Relationship
            builder.HasOne(f => f.FactorStatus)
                   .WithMany() // Assuming a one-to-many relationship
                   .HasForeignKey(f => f.FactorStatusId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Configuring Contact Relationship
            builder.HasOne(f => f.Contact)
                   .WithMany() // Assuming a one-to-many relationship
                   .HasForeignKey(f => f.ContactId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Configuring ParentAccount Relationship
            builder.HasOne(f => f.ParentAccount)
                   .WithMany() // Assuming a one-to-many relationship
                   .HasForeignKey(f => f.ParentAccountId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Configuring Owner Relationship
            builder.HasOne(f => f.ContactOwner)
                   .WithMany() // Assuming a one-to-many relationship
                   .HasForeignKey(f => f.ContactOwnerId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Configuring Collection Relationships
            builder.HasMany(f => f.PaymentMethods)
                   .WithOne()
                   .HasForeignKey("FactorId")
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(f => f.Addresses)
                   .WithOne()
                   .HasForeignKey("FactorId")
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(f => f.Emails)
                   .WithOne()
                   .HasForeignKey("FactorId")
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(f => f.Phones)
                   .WithOne()
                   .HasForeignKey("FactorId")
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
