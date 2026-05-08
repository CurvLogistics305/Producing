using ProducingAPI.Core.Domain.Entities.BusinessEntity.Carriers;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Customers;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation
{
    //NOTE: Mos po duhet me shtu LocationInfoId
    public class Phone
    {
        [Key]
        public int PhoneId { get; set; }
        [Required]
        public string Number { get; set; }
        public string? Extension { get; set; }
        public string? Type { get; set; }
        public bool IsPrimary { get; set; }
        public bool Deleted { get; set; }

        // Foreign Key
        public int CountryId { get; set; }

        // Navigation property
        [ForeignKey("CountryId")]
        public Country Country { get; set; }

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
