namespace ProducingAPI.Core.Domain.DTOs.Entities.Contact.Address
{
    public class CreateAddressDto
    {
        public string Line1 { get; set; }
        public string Line2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public double? Lon { get; set; }
        public double? Lat { get; set; }
        public string Type { get; set; }
        public bool IsPrimary { get; set; }

        // Reference to Country
        public int? CountryId { get; set; }

        public int? ContactInfoId { get; set; }
        public int? CustomerId { get; set; }
        public int? CarrierId { get; set; }
    }
}
