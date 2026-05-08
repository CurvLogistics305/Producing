namespace ProducingAPI.Core.Domain.DTOs.Entities.Accounts.AccountDetail
{
    public class CreateAccountDetailDto
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public string McNumber { get; set; }
        public string DotNumber { get; set; }
        public bool IsShareable { get; set; }
    }
}