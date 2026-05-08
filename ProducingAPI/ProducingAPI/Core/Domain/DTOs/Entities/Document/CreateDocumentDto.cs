namespace ProducingAPI.Core.Domain.DTOs.Entities.Document
{
    public class CreateDocumentDto
    {
        public string Title { get; set; }
        public int DocTypeId { get; set; }
        public string CreatedById { get; set; }
    }
}
//public ICollection<Guid> FileIds { get; set; } // List of IDs of files to be associated
