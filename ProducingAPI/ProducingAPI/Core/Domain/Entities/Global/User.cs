using ProducingAPI.Core.Domain.Entities.Base;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Orders;
using ProducingAPI.Core.Domain.Entities.Chat;
using ProducingAPI.Core.Domain.Entities.Global.Groups;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.Global
{
    public class User : BaseEntity
    {
        [Key]
        public string UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Title { get; set; }
        public string Email { get; set; }
        public string AvatarUrl { get; set; }
        public List<string> Roles { get; set; }//Roles come from CurvIdentity

        public decimal? CommissionRate { get; set; }

        public int? ContactInfoId { get; set; } // Add reference to ContactInfo
        [ForeignKey("ContactInfoId")]
        public ContactInfo ContactInfo { get; set; }

        public bool? EnableNotifications { get; set; }

        public bool IsActive { get; set; }
        public DateTime? DeactivatedOn { get; set; }

        public ICollection<OrderShare> OrderShares { get; set; } = [];
        public ICollection<Message> Messages { get; set; } = [];
        public ICollection<ChatRoomUser> ChatRoomUsers { get; set; } = [];
        public ICollection<UserGroup> UserGroups { get; set; } = [];

        //public ICollection<Document> Documents { get; set; } = [];
        public ICollection<AppFile> AppFiles { get; set; } = [];
    }
}
//public ICollection<Email> Emails { get; set; } = new List<Email>();
//public ICollection<Phone> Phones { get; set; } = new List<Phone>();
//public ICollection<Address> Addresses { get; set; } = new List<Address>();
//public string CreatedById { get; set; }
//[ForeignKey("CreatedById")]
//public User CreatedBy { get; set; }
//public DateTime? CreatedAt { get; set; }

//public string UpdatedById { get; set; }
//[ForeignKey("UpdatedById")]
//public User UpdatedBy { get; set; }
//public DateTime? UpdatedAt { get; set; }