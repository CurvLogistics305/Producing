using ProducingAPI.Core.Domain.DTOs.BaseDTO;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Document
{
    public class UpdateDocumentDto : BaseEntityDto
    {
        public string Title { get; set; }
        public int DocTypeId { get; set; }
        public List<Guid> FileIds { get; set; } = []; // List of IDs of files to be associated or updated
    }
}
