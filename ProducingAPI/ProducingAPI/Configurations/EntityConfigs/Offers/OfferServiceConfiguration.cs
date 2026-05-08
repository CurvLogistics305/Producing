using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers;

namespace ProducingAPI.Configurations.EntityConfigs.Offers
{
    public class OfferServiceConfiguration : IEntityTypeConfiguration<OfferService>
    {
        public void Configure(EntityTypeBuilder<OfferService> builder)
        {
            // Configure the primary key
            builder.HasKey(os => os.ServiceId);

            // Configure the Key property
            builder.Property(os => os.Key)
                .IsRequired()
                .HasMaxLength(50); // Optionally set a max length for Key

            // Configure the Value property
            builder.Property(os => os.Value)
                .IsRequired()
                .HasMaxLength(100); // Optionally set a max length for Value
        }
    }
}
