using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;

namespace ProducingAPI.Configurations.EntityConfigs.Reports
{
    public class ReportFilterConfiguration : IEntityTypeConfiguration<ReportFilter>
    {
        public void Configure(EntityTypeBuilder<ReportFilter> builder)
        {
            builder.HasKey(f => f.ReportFilterId);

            builder.Property(f => f.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(f => f.Label)
                   .HasMaxLength(150);

            builder.Property(f => f.Type)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(f => f.DefaultValue)
                   .HasMaxLength(300);

            builder.Property(f => f.DataSource)
                   .HasMaxLength(500);

            builder.HasOne(f => f.Report)
                   .WithMany(r => r.Filters)
                   .HasForeignKey(f => f.ReportId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
