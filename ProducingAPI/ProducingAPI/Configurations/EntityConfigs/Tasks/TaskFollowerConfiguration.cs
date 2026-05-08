using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Tasks;

namespace ProducingAPI.Configurations.EntityConfigs.Tasks
{
    public class TaskFollowerConfiguration : IEntityTypeConfiguration<TaskFollower>
    {
        public void Configure(EntityTypeBuilder<TaskFollower> builder)
        {
            // Composite primary key
            builder.HasKey(tf => new { tf.TaskId, tf.UserId });

            // Relationship with Task (Many-to-One)
            builder.HasOne(tf => tf.Task)
                   .WithMany(t => t.Followers)  // A Task can have many followers
                   .HasForeignKey(tf => tf.TaskId)
                   .OnDelete(DeleteBehavior.Cascade);  // When a Task is deleted, its followers should be deleted

            // Relationship with User (Many-to-One)
            builder.HasOne(tf => tf.User)
                   .WithMany()  // Assuming User doesn't have a collection of TaskFollowers
                   .HasForeignKey(tf => tf.UserId)
                   .OnDelete(DeleteBehavior.Restrict);  // Prevent deleting a User if referenced as a follower
        }
    }
}
