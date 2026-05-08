using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;

namespace ProducingAPI.Configurations.EntityConfigs.Documents
{
    public class DocTypeConfiguration : IEntityTypeConfiguration<DocType>
    {
        public void Configure(EntityTypeBuilder<DocType> builder)
        {
            // Configure the primary key
            builder.HasKey(dt => dt.DocTypeId);

            // Configure the Type property
            builder.Property(dt => dt.Type)
                .IsRequired()
                .HasMaxLength(100); // Optionally set a max length for Type

            // Configure the Description property
            builder.Property(dt => dt.Description)
                .HasMaxLength(250); // Optionally set a max length for Description
        }
    }
}
