using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskEntity = ProducingAPI.Core.Domain.Entities.BusinessEntity.Tasks.Task;

namespace ProducingAPI.Configurations.EntityConfigs.Tasks
{
    public class TaskConfiguration : IEntityTypeConfiguration<TaskEntity>
    {
        public void Configure(EntityTypeBuilder<TaskEntity> builder)
        {
            // Primary key
            builder.HasKey(t => t.TaskId);

            // Property configurations

            // Relationship with CreatedBy (Many-to-One)
            builder.HasOne(t => t.CreatedBy)
                   .WithMany()  // Assuming User doesn't have a collection of Tasks they created
                   .HasForeignKey(t => t.CreatedById)
                   .OnDelete(DeleteBehavior.Restrict);  // Prevent deletion of the user if referenced

            // Relationship with Assignee (Many-to-One)
            builder.HasOne(t => t.Assignee)
                   .WithMany()  // Assuming User doesn't have a collection of Tasks they are assigned to
                   .HasForeignKey(t => t.AssigneeId)
                   .OnDelete(DeleteBehavior.Restrict);  // Prevent deletion of the assignee if referenced

            // Relationship with Links (One-to-Many)
            builder.HasMany(t => t.Links)
                   .WithOne()
                   .HasForeignKey("TaskId")
                   .OnDelete(DeleteBehavior.Cascade);  // Links should be deleted when the Task is deleted

            // Relationship with Reminders (One-to-Many)
            builder.HasMany(t => t.Reminders)
                   .WithOne()
                   .HasForeignKey("TaskId")
                   .OnDelete(DeleteBehavior.Cascade);  // Reminders should be deleted when the Task is deleted
        }
    }

}
