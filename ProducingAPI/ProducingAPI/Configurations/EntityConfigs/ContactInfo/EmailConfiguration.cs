using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;

namespace ProducingAPI.Configurations.EntityConfigs.ContactInfo
{
    public class EmailConfiguration : IEntityTypeConfiguration<Email>
    {
        public void Configure(EntityTypeBuilder<Email> builder)
        {
            builder.HasKey(e => e.EmailId);

            // Configuring the UserId foreign key if necessary
            //builder.HasOne<User>()
            //       .WithMany(u => u.Emails)
            //       .HasForeignKey("UserId");

            // Configuring foreign key to ContactInfo
            //builder.HasOne(e => e.ContactInfo)
            //       .WithMany(ci => ci.Emails)
            //       .HasForeignKey(e => e.ContactInfoId)
            //       .OnDelete(DeleteBehavior.Cascade); // Or set to DeleteBehavior.Restrict if cascading deletes are not required

            builder.HasOne(a => a.ContactInfo)
                   .WithMany(ci => ci.Emails)
                   .HasForeignKey(a => a.ContactInfoId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Customer)
                   .WithMany(c => c.Emails)
                   .HasForeignKey(a => a.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.Carrier)
                   .WithMany(ca => ca.Emails)
                   .HasForeignKey(a => a.CarrierId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
