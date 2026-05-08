namespace ProducingAPI.Core.Domain.DTOs.Entities.Contact.Email
{
    public class GetEmailDto
    {
        public int EmailId { get; set; }
        public string EmailAddress { get; set; }
        public string Type { get; set; }
        public bool IsPrimary { get; set; }

        public int? ContactInfoId { get; set; }
        public int? CustomerId { get; set; }
        public int? CarrierId { get; set; }

        public DateTime? CreatedDate { get; set; }
    }
}