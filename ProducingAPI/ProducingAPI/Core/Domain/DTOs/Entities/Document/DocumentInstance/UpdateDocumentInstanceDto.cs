namespace ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance
{
    public class UpdateDocumentInstanceDto
    {
        public string? Title { get; set; }
        public string? DataJson { get; set; }
        public string? Status { get; set; } // allow Finalizing
        public DateTime? LastAccessedAt { get; set; }
    }
}
