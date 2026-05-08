using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;

namespace ProducingAPI.Configurations.EntityConfigs.Documents
{
    public class DocumentInstanceConfiguration : BaseEntityConfiguration<DocumentInstance>
    {
        public override void Configure(EntityTypeBuilder<DocumentInstance> builder)
        {
            base.Configure(builder);

            builder.HasKey(d => d.DocumentInstanceId);

            builder.Property(d => d.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(d => d.DataJson)
                   .IsRequired()
                   .HasColumnType("nvarchar(max)");

            builder.Property(d => d.RenderedHtml)
                   .HasColumnType("nvarchar(max)");

            builder.Property(d => d.Status)
                   .HasMaxLength(30)
                   .HasDefaultValue("Draft");

            builder.HasOne(d => d.Template)
                   .WithMany()
                   .HasForeignKey(d => d.DocumentTemplateId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.File)
                   .WithMany()
                   .HasForeignKey(d => d.FileId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(d => d.User)
                   .WithMany()
                   .HasForeignKey(d => d.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
