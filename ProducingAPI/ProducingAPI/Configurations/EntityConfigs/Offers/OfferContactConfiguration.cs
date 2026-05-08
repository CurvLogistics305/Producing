using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers;

namespace ProducingAPI.Configurations.EntityConfigs.Offers
{
    public class OfferContactConfiguration : IEntityTypeConfiguration<OfferContact>
    {
        public void Configure(EntityTypeBuilder<OfferContact> builder)
        {
            // Configure the primary key
            builder.HasKey(oc => oc.OfferContactId);

            // Configure the Name property
            builder.Property(oc => oc.Name)
                .IsRequired()
                .HasMaxLength(100); // Optionally set a max length for Name

            // Configure foreign key relationship with ContactInfo
            builder.HasOne(oc => oc.ContactInfo)
                .WithMany() // Assuming ContactInfo has a one-to-many relationship with OfferContact
                .HasForeignKey(oc => oc.ContactInfoId)
                .OnDelete(DeleteBehavior.Cascade); // Set cascade delete behavior
        }
    }
}
