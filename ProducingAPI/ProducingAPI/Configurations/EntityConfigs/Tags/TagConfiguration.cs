using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Tags;

namespace ProducingAPI.Configurations.EntityConfigs.Tags
{
    public class TagConfiguration : IEntityTypeConfiguration<Tag>
    {
        public void Configure(EntityTypeBuilder<Tag> builder)
        {
            // Set primary key
            builder.HasKey(t => t.TagId);

            // Property configurations
            builder.Property(t => t.Type)
                .IsRequired()
                .HasMaxLength(100); // Assuming a reasonable max length for the Type field

            builder.Property(t => t.Scope)
                .IsRequired()
                .HasMaxLength(100); // Assuming a reasonable max length for the Scope field

            builder.Property(t => t.TagName)
                .IsRequired()
                .HasMaxLength(255); // Assuming a reasonable max length for the TagName field
        }
    }
}
