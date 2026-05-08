using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;

namespace ProducingAPI.Configurations.EntityConfigs.Reports
{
    public class ReportTemplateConfiguration : BaseEntityConfiguration<ReportTemplate>
    {
        public override void Configure(EntityTypeBuilder<ReportTemplate> builder)
        {
            base.Configure(builder);

            builder.HasKey(t => t.ReportTemplateId);

            builder.Property(t => t.TemplateName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(t => t.TemplateEngine)
                   .HasMaxLength(50);

            builder.HasOne(t => t.Report)
                   .WithMany(r => r.Templates)
                   .HasForeignKey(t => t.ReportId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(t => t.File)
                   .WithMany()
                   .HasForeignKey(t => t.FileId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
