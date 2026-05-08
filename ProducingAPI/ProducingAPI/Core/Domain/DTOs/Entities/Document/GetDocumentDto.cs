using ProducingAPI.Core.Domain.DTOs.BaseDTO;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocType;

namespace ProducingAPI.Core.Domain.DTOs.Entities.Document
{
    public class GetDocumentDto : BaseEntityDto
    {
        public int DocumentId { get; set; }
        public string Title { get; set; }

        public int DocTypeId { get; set; }
        public GetDocTypeDto? DocType { get; set; }

        public List<Guid> FileIds { get; set; } = []; // List of associated AppFile IDs
        public int FileCount { get; set; }
    }
}
