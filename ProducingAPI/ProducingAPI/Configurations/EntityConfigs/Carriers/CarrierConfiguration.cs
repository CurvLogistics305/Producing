using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;

namespace ProducingAPI.Configurations.EntityConfigs.Carriers
{
    public class CarrierConfiguration : BaseEntityConfiguration<Carrier>//IEntityTypeConfiguration<Carrier>
    {
        public override void Configure(EntityTypeBuilder<Carrier> builder)
        {
            base.Configure(builder);

            // Primary Key
            builder.HasKey(c => c.CarrierId);

            // Property Configurations

            // Configuring CarrierName property
            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(200); // Adjust length based on your needs

            // Configuring FederalEIN property
            builder.Property(c => c.FederalEIN)
                   .HasMaxLength(50); // Adjust length based on your needs

            // Configuring Arb property
            builder.Property(c => c.Arb)
                   .HasMaxLength(100); // Adjust length based on your needs

            // Configuring Type property
            builder.Property(c => c.Type)
                   .HasMaxLength(50); // Adjust length based on your needs

            // Configuring McNumber property
            builder.Property(c => c.McNumber)
                   .IsRequired()
                   .HasMaxLength(50); // Adjust length based on your needs

            // Configuring DotNumber property
            builder.Property(c => c.DotNumber)
                   .IsRequired()
                   .HasMaxLength(50);

            // Relationships
            // Configuring relationship with ContactInfo
            //builder.HasOne(c => c.ContactInfo)
            //       .WithMany()
            //       .HasForeignKey(c => c.ContactInfoId)
            //       .OnDelete(DeleteBehavior.Restrict);

            // CarrierStatus relationship (one-to-one or many-to-one)
            builder.HasOne(c => c.Status)
                   .WithMany() // Assuming CarrierStatus can be shared; use WithOne() if it's one-to-one
                   .HasForeignKey(c => c.CarrierStatusId)
                   .OnDelete(DeleteBehavior.Restrict);

            // BusinessClaim relationship (one-to-one or many-to-one)
            builder.HasOne(c => c.Claim)
                   .WithMany() // Assuming BusinessClaim can be shared; use WithOne() if it's one-to-one
                   .HasForeignKey(c => c.ClaimId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Billing relationship (one-to-one or many-to-one)
            builder.HasOne(c => c.Billing)
                   .WithMany() // Assuming Billing can be shared; use WithOne() if it's one-to-one
                   .HasForeignKey(c => c.BillingId)
                   .OnDelete(DeleteBehavior.Restrict);

            // CustomerContact relationship (one-to-one or many-to-one)
            //builder.HasOne(c => c.CustomerContact)
            //       .WithMany() // Assuming CustomerContact can be shared; use WithOne() if it's one-to-one
            //       .HasForeignKey(c => c.CustomerContactId)
            //       .OnDelete(DeleteBehavior.Restrict);

            // Customer - ContactOwner relationship (one-to-one or many-to-one)
            //builder.HasOne(c => c.ContactOwner)
            //       .WithMany() // Assuming CustomerOwner can be shared; use WithOne() if it's one-to-one
            //       .HasForeignKey(c => c.ContactOwnerId)
            //       .OnDelete(DeleteBehavior.Restrict);

            // ParentAccount relationship (one-to-one or many-to-one)
            builder.HasOne(c => c.ParentAccount)
                   .WithMany() // Assuming Account can be shared; use WithOne() if it's one-to-one
                   .HasForeignKey(c => c.ParentAccountId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Authority relationship (one-to-one or many-to-one)
            builder.HasOne(c => c.Authority)
                   .WithMany() // Assuming Authority can be shared; use WithOne() if it's one-to-one
                   .HasForeignKey(c => c.AuthorityId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Collection relationships (one-to-many)

            // Scac
            builder.HasMany(c => c.Scac)
                   .WithOne()
                   .HasForeignKey("CarrierId")
                   .OnDelete(DeleteBehavior.Cascade);

            // Equipment
            builder.HasMany(c => c.Equipments)
                   .WithOne()
                   .HasForeignKey("CarrierId")
                   .OnDelete(DeleteBehavior.Cascade);

            // Insurance
            builder.HasMany(c => c.Insurances)
                   .WithOne()
                   .HasForeignKey("CarrierId")
                   .OnDelete(DeleteBehavior.Cascade);

            // PaymentMethod
            builder.HasMany(c => c.PaymentMethods)
                   .WithOne()
                   .HasForeignKey("CarrierId")
                   .OnDelete(DeleteBehavior.Cascade);

            // PaymentTerm
            builder.HasMany(c => c.PaymentTerms)
                   .WithOne()
                   .HasForeignKey("CarrierId")
                   .OnDelete(DeleteBehavior.Cascade);

            // Mode
            builder.HasMany(c => c.Modes)
                   .WithOne()
                   .HasForeignKey("CarrierId")
                   .OnDelete(DeleteBehavior.Cascade);

            // Service
            builder.HasMany(c => c.CarrierServices)
                   .WithOne()
                   .HasForeignKey("CarrierId")
                   .OnDelete(DeleteBehavior.Cascade);

            // AllowedCurrencies
            builder.HasMany(c => c.AllowedCurrencies)
                   .WithOne()
                   .HasForeignKey("CarrierId")
                   .OnDelete(DeleteBehavior.Cascade);

            // OfferContacts
            builder.HasMany(c => c.OfferContacts)
                   .WithOne()
                   .HasForeignKey("CarrierId")
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
