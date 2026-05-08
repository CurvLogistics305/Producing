using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Incidents;

namespace ProducingAPI.Configurations.EntityConfigs.Incidents
{
    public class IncidentConfiguration : IEntityTypeConfiguration<Incident>
    {
        public void Configure(EntityTypeBuilder<Incident> builder)
        {
            // Primary key
            builder.HasKey(i => i.IncidentId);

            // Relationship with IncidentDocument (One-to-One)
            builder.HasOne(i => i.IncidentDocument)
                   .WithOne()  // Assuming IncidentDocument does not reference multiple Incidents
                   .HasForeignKey<Incident>(i => i.IncidentDocumentId)
                   .OnDelete(DeleteBehavior.Cascade);  // Deleting Incident should delete its IncidentDocument
        }
    }
}
