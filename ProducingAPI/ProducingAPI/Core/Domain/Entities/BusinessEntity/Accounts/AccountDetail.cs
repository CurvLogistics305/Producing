using ProducingAPI.Core.Domain.Entities.BusinessEntity.ContactInformation;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Offers;
using System.ComponentModel.DataAnnotations;

namespace ProducingAPI.Core.Domain.Entities.BusinessEntity.Accounts
{
    public class AccountDetail
    {
        [Key]
        public int AccountDetailId { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public string McNumber { get; set; }
        public string DotNumber { get; set; }
        public bool IsShareable { get; set; }

        public ICollection<OfferContact> OfferContacts { get; set; }
        public ICollection<Email> Emails { get; set; }
    }
}