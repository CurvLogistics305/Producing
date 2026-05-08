using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;

namespace ProducingAPI.Configurations.EntityConfigs.ContactInfo
{
    public class AddressConfiguration : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.HasKey(a => a.AddressId);

            // Configuring foreign key to User
            //builder.HasOne<User>()
            //       .WithMany(u => u.Addresses)
            //       .HasForeignKey("UserId");

            // Configuring foreign key to Country
            builder.HasOne(a => a.Country)
                   .WithMany()
                   .IsRequired(true)
                   .HasForeignKey(a => a.CountryId);

            // Configuring foreign key to ContactInfo
            //builder.HasOne(a => a.ContactInfo)
            //       .WithMany(ci => ci.Addresses)
            //       .HasForeignKey(a => a.ContactInfoId)
            //       .OnDelete(DeleteBehavior.Cascade); // Or set to DeleteBehavior.Restrict if cascading deletes are not required

            builder.HasOne(a => a.ContactInfo)
                   .WithMany(ci => ci.Addresses)
                   .HasForeignKey(a => a.ContactInfoId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Customer)
                   .WithMany(c => c.Addresses)
                   .HasForeignKey(a => a.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.Carrier)
                   .WithMany(ca => ca.Addresses)
                   .HasForeignKey(a => a.CarrierId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(a => a.Billings)
                   .WithOne(b => b.BillingAddress)
                   .HasForeignKey(b => b.BillingAddressId)
                   .OnDelete(DeleteBehavior.NoAction); //NOTE: kqyr mos duhet ndrysh
        }
    }
}
