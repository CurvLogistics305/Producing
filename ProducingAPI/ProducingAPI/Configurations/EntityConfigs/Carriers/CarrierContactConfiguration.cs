using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;

namespace ProducingAPI.Configurations.EntityConfigs.Carriers
{
    public class CarrierContactConfiguration : IEntityTypeConfiguration<CarrierContact>
    {
        public void Configure(EntityTypeBuilder<CarrierContact> builder)
        {
            // Primary Key
            builder.HasKey(cc => cc.CarrierContactId);

            // Property Configurations

            // Configuring Name property
            builder.Property(cc => cc.Name)
                   .IsRequired() // Assuming Name is required
                   .HasMaxLength(100); // Adjust length based on your needs

            // Relationships
            builder.HasOne(cc => cc.Carrier)
               .WithMany(c => c.CarrierContacts)
               .HasForeignKey(cc => cc.CarrierId)
               .OnDelete(DeleteBehavior.Cascade);

            // ContactInfo relationship (one-to-one)
            builder.HasOne(cc => cc.ContactInfo)
                   .WithMany() // Assuming ContactInfo can be associated with multiple CarrierContacts; use .WithOne() if it's a one-to-one relationship
                   .HasForeignKey(cc => cc.ContactInfoId)
                   .OnDelete(DeleteBehavior.Restrict); // Use Restrict or SetNull depending on desired behavior
        }
    }
}
