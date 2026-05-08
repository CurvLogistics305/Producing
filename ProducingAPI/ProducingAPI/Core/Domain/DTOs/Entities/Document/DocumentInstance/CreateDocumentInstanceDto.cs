namespace ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance
{
    public class CreateDocumentInstanceDto
    {
        public int? DocumentTemplateId { get; set; }
        public string Title { get; set; } = default!;
        public string DataJson { get; set; } = default!; // UI sends JSON string
        public int? OrderId { get; set; }
        public int? ShipmentId { get; set; }
        public int? CustomerId { get; set; }

        public int? CustomerCreditApplicationId { get; set; }

        public string? UserId { get; set; }
        public string? Mode { get; set; }
        //public DateTime LastAccessedAt { get; set; }
    }
}
