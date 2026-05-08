using ProducingAPI.Core.Domain.Entities.Global;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Tasks
{
    public class Task
    {
        [Key]
        public int TaskId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Completed { get; set; }
        public bool Overdue { get; set; }
        public DateTime DueDate { get; set; }

        public string CreatedById { get; set; }
        [ForeignKey("CreatedById")]
        public User CreatedBy { get; set; }

        public string AssigneeId { get; set; }
        [ForeignKey("AssigneeId")]
        public User Assignee { get; set; }

        public ICollection<TaskFollower> Followers { get; set; }
        //NOTE: Nese kshtu, atehere te Link duhet me ekzistu TaskId, e kqyr kur to vakti
        public ICollection<Link> Links { get; set; }
        //NOTE: Njejt si Link
        public ICollection<Reminder> Reminders { get; set; }
    }
}
