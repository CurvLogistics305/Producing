using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;

namespace ProducingAPI.Configurations.EntityConfigs.Documents
{
    public class DocumentTemplateConfiguration : BaseEntityConfiguration<DocumentTemplate>
    {
        public override void Configure(EntityTypeBuilder<DocumentTemplate> builder)
        {
            base.Configure(builder);

            builder.HasKey(d => d.DocumentTemplateId);

            builder.Property(d => d.Name)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(d => d.TemplateCode)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(d => d.HtmlContent)
                   .IsRequired();

            builder.Property(d => d.CssContent)
                   .HasColumnType("nvarchar(max)");

            builder.Property(d => d.SchemaJson)
                   .HasColumnType("nvarchar(max)");

            builder.Property(d => d.IsActive)
                   .HasDefaultValue(true);
        }
    }
}
