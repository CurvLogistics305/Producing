using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;

namespace ProducingAPI.Configurations.EntityConfigs.ContactInfo
{
    public class PhoneConfiguration : IEntityTypeConfiguration<Phone>
    {
        public void Configure(EntityTypeBuilder<Phone> builder)
        {
            builder.HasKey(p => p.PhoneId);

            // Configuring foreign key to User
            //builder.HasOne<User>()
            //       .WithMany(u => u.Phones)
            //       .HasForeignKey("UserId");

            // Configuring foreign key to Country
            builder.HasOne(p => p.Country)
                   .WithMany()
                   .HasForeignKey(p => p.CountryId);

            // Configuring foreign key to ContactInfo
            //builder.HasOne(p => p.ContactInfo)
            //       .WithMany(ci => ci.Phones)
            //       .HasForeignKey(p => p.ContactInfoId)
            //       .OnDelete(DeleteBehavior.Cascade); // Or set to DeleteBehavior.Restrict if cascading deletes are not required

            builder.HasOne(a => a.ContactInfo)
                   .WithMany(ci => ci.Phones)
                   .HasForeignKey(a => a.ContactInfoId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Customer)
                   .WithMany(c => c.Phones)
                   .HasForeignKey(a => a.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.Carrier)
                   .WithMany(ca => ca.Phones)
                   .HasForeignKey(a => a.CarrierId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
