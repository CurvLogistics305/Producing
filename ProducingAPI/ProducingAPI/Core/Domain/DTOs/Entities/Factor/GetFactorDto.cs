namespace ProducingAPI.Core.Domain.DTOs.Entities.Factor
{
    public class GetFactorDto
    {
        public int FactorId { get; set; }
        public string Name { get; set; }
        public int FactorStatusId { get; set; }
        public int ContactId { get; set; }
        public int ParentAccountId { get; set; }
        public int ContactOwnerId { get; set; }

        // Collection IDs
        public ICollection<int> PaymentMethodIds { get; set; }
        public ICollection<int> AddressIds { get; set; }
        public ICollection<int> EmailIds { get; set; }
        public ICollection<int> PhoneIds { get; set; }
    }
}
