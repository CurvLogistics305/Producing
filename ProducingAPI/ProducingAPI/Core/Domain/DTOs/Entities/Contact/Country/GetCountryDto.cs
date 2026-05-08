namespace ProducingAPI.Core.Domain.DTOs.Entities.Contact.Country
{
    public class GetCountryDto
    {
        public int CountryId { get; set; }
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
        public string PhoneCode { get; set; }
    }
}
