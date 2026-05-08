using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;

namespace ProducingAPI.Configurations.EntityConfigs.Reports
{
    public class ReportConfiguration : BaseEntityConfiguration<Report>
    {
        public override void Configure(EntityTypeBuilder<Report> builder)
        {
            base.Configure(builder);

            builder.HasKey(r => r.ReportId);

            builder.Property(r => r.Name)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(r => r.Category)
                   .HasMaxLength(200);

            builder.Property(r => r.Description)
                   .HasMaxLength(500);

            builder.Property(r => r.DataSource)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(r => r.DataSourceType)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(r => r.OutputType)
                   .HasMaxLength(100);

            builder.HasMany(r => r.Filters)
                   .WithOne(f => f.Report)
                   .HasForeignKey(f => f.ReportId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(r => r.Templates)
                   .WithOne(t => t.Report)
                   .HasForeignKey(t => t.ReportId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(r => r.Permissions)
                   .WithOne(p => p.Report)
                   .HasForeignKey(p => p.ReportId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(r => r.Versions)
                   .WithOne(v => v.Report)
                   .HasForeignKey(v => v.ReportId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(r => r.Executions)
                   .WithOne(e => e.Report)
                   .HasForeignKey(e => e.ReportId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
