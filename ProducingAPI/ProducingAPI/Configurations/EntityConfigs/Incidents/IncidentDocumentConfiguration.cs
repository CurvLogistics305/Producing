using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Incidents;

namespace ProducingAPI.Configurations.EntityConfigs.Incidents
{
    public class IncidentDocumentConfiguration : IEntityTypeConfiguration<IncidentDocument>
    {
        public void Configure(EntityTypeBuilder<IncidentDocument> builder)
        {
            // Primary key
            builder.HasKey(id => id.IncidentDocumentId);

            builder.Property(id => id.ReportedDate)
                   .IsRequired();

            // Relationship with Reason (Many-to-One)
            builder.HasOne(id => id.Reason)
                   .WithMany()  // Assuming Reason doesn't have a collection of IncidentDocuments
                   .HasForeignKey(id => id.ReasonId)
                   .OnDelete(DeleteBehavior.Cascade);  // Prevent deletion of Reason if referenced

            // Relationship with TaskEntity (Many-to-One)
            builder.HasOne(id => id.Task)
                   .WithMany()  // Assuming TaskEntity doesn't have a collection of IncidentDocuments
                   .HasForeignKey(id => id.TaskId)
                   .OnDelete(DeleteBehavior.Restrict);  // Prevent deletion of Task if referenced
        }
    }
}