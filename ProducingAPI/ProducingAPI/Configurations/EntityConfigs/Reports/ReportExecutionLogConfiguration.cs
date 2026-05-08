using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;

namespace ProducingAPI.Configurations.EntityConfigs.Reports
{
    public class ReportExecutionLogConfiguration : BaseEntityConfiguration<ReportExecutionLog>
    {
        public override void Configure(EntityTypeBuilder<ReportExecutionLog> builder)
        {
            base.Configure(builder);

            builder.HasKey(e => e.ReportExecutionLogId);

            builder.Property(e => e.ParametersJson)
                   .HasMaxLength(2000);

            builder.Property(e => e.ErrorMessage)
                   .HasMaxLength(1000);

            builder.HasOne(e => e.Report)
                   .WithMany(r => r.Executions)
                   .HasForeignKey(e => e.ReportId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.ExecutedBy)
                   .WithMany()
                   .HasForeignKey(e => e.ExecutedById)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
