namespace ProducingAPI.Core.Domain.DTOs.Entities.Contact.Address
{
    public class GetAddressDto
    {
        public int AddressId { get; set; }
        public string Line1 { get; set; }
        public string Line2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public double? Lon { get; set; }
        public double? Lat { get; set; }
        public string Type { get; set; }
        public bool IsPrimary { get; set; }
        public bool? Deleted { get; set; }

        // Country details
        public int? CountryId { get; set; }
        public string? CountryName { get; set; }

        public int? ContactInfoId { get; set; }
        public int? CustomerId { get; set; }
        public int? CarrierId { get; set; }

        public DateTime? CreatedDate { get; set; }

        public ICollection<int> BillingIds { get; set; }
    }
}
