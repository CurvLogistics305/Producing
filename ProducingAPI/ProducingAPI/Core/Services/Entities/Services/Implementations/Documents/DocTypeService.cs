using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocType;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;
using ProducingAPI.Core.Services.Entities.Interfaces.Documents;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Documents;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Documents
{
    public class DocTypeService(IDocTypeRepository docTypeRepository) : IDocTypeService
    {
        private readonly IDocTypeRepository _docTypeRepository = docTypeRepository;

        public async Task<GetDocTypeDto> GetDocTypeByIdAsync(int docTypeId)
        {
            var docType = await _docTypeRepository.GetByIdAsync(docTypeId);

            return docType == null
                ? throw new Exception("DocType not found")
                : new GetDocTypeDto
                {
                    DocTypeId = docType.DocTypeId,
                    Type = docType.Type,
                    Description = docType.Description
                };
        }

        public async Task<List<GetDocTypeDto>> GetAllDocTypesAsync()
        {
            var docTypes = await _docTypeRepository.GetAllAsync();

            return [.. docTypes.Select(dt => new GetDocTypeDto
            {
                DocTypeId = dt.DocTypeId,
                Type = dt.Type,
                Description = dt.Description
            })];
        }

        public async Task<int> CreateDocTypeAsync(CreateDocTypeDto docTypeDto)
        {
            var docType = new DocType
            {
                Type = docTypeDto.Type,
                Description = docTypeDto.Description
            };

            await _docTypeRepository.AddAsync(docType);

            return docType.DocTypeId;
        }

        public async Task UpdateDocTypeAsync(int docTypeId, UpdateDocTypeDto docTypeDto)
        {
            var docType = await _docTypeRepository.GetByIdAsync(docTypeId) ??
                throw new Exception("DocType not found");

            docType.Type = docTypeDto.Type;
            docType.Description = docTypeDto.Description;

            await _docTypeRepository.UpdateAsync(docType);
        }

        public async Task DeleteDocTypeAsync(int docTypeId)
        {
            await _docTypeRepository.DeleteAsync(docTypeId);
        }
    }
}
