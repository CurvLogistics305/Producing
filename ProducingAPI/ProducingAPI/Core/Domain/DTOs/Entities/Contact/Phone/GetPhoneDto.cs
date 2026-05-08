namespace ProducingAPI.Core.Domain.DTOs.Entities.Contact.Phone
{
    public class GetPhoneDto
    {
        public int PhoneId { get; set; }
        public string Number { get; set; }
        public string? Extension { get; set; }
        public string? Type { get; set; }
        public bool IsPrimary { get; set; }
        public bool Deleted { get; set; }
        public int CountryId { get; set; }
        public string? CountryName { get; set; }

        public int? ContactInfoId { get; set; }
        public int? CustomerId { get; set; }
        public int? CarrierId { get; set; }

        public DateTime? CreatedDate { get; set; }
    }
}
