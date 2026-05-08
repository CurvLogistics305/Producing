namespace ProducingAPI.Core.Domain.DTOs.Entities.Insurances
{
    public class CreateInsuranceDto
    {
        public string InsuranceType { get; set; }
        public int Amount { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Provider { get; set; }

        public string Producer { get; set; }
        public string Notes { get; set; }
        public int PolicyNo { get; set; }
        public string State { get; set; }
        public bool RefCoverage { get; set; }
    }
}
