using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation
{
    //NOTE: Mos po duhet me shtu LocationInfoId
    public class Email
    {
        [Key]
        public int EmailId { get; set; }
        [Required]
        public string EmailAddress { get; set; }
        public string Type { get; set; }
        public bool IsPrimary { get; set; }

        public int? ContactInfoId { get; set; }

        [ForeignKey("ContactInfoId")]
        public ContactInfo ContactInfo { get; set; }

        public int? CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; }

        public int? CarrierId { get; set; }
        [ForeignKey("CarrierId")]
        public Carrier Carrier { get; set; }

        public DateTime? CreatedDate { get; set; }
    }
}
