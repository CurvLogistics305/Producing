using ProducingAPI.Core.Domain.DTOs.Entities.Document;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.GlobalSearch;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;
using ProducingAPI.Core.Services.Entities.Interfaces.Documents;
using ProducingAPI.Core.Services.Entities.Services.Interfaces.Documents;
using ProducingAPI.Core.Services.FileHandler;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Documents;

namespace ProducingAPI.Core.Services.Entities.Services.Implementations.Documents
{
    public class DocumentService(
            IDocumentRepository documentRepository,
            IDocTypeService docTypeService,
            IFileService fileService) : IDocumentService
    {
        private readonly IDocumentRepository _documentRepository = documentRepository;
        private readonly IDocTypeService _docTypeService = docTypeService;
        private readonly IFileService _fileService = fileService;

        public async Task<List<SearchItemDto>> SearchAsync(string query)
        {
            var documents = await _documentRepository.SearchAsync(query, 10);

            return [.. documents.Select(d => new SearchItemDto
            {
                Id = d.DocumentId,

                // Main identity
                Label = d.Title ?? "Untitled Document",

                // Context
                SubLabel =
                    d.DocType != null ? d.DocType.Type :
                    d.Files.FirstOrDefault() != null ? d.Files.First().FileName :
                    d.CreatedBy != null ? $"{d.CreatedBy.FirstName} {d.CreatedBy.LastName}" :
                    null,

                Type = "Document",

                Route = $"/documents/view/{d.DocumentId}"
            })];
        }

        // ===============================
        // GET BY ID
        // ===============================
        public async Task<GetDocumentDto> GetDocumentByIdAsync(int documentId)
        {
            var document = await _documentRepository.GetDocumentDetailsByIdAsync(documentId)
                ?? throw new Exception("Document not found");

            return document;
        }

        // ===============================
        // PAGINATION
        // ===============================
        public async Task<PaginatedResult<GetDocumentDto>> GetDocumentsPaginatedAsync(DocumentQueryParameters parameters)
        {
            return await _documentRepository.GetDocumentsPaginatedAsync(parameters);
        }

        // ===============================
        // CREATE
        // ===============================
        public async Task<int> CreateDocumentAsync(CreateDocumentDto dto)
        {
            _ = await _docTypeService.GetDocTypeByIdAsync(dto.DocTypeId)
                ?? throw new Exception("DocType not found");

            var document = new Document
            {
                Title = dto.Title,
                DocTypeId = dto.DocTypeId,
                CreatedById = dto.CreatedById,
                UpdatedById = dto.CreatedById
            };

            await _documentRepository.AddAsync(document);

            return document.DocumentId;
        }

        // ===============================
        // UPDATE
        // ===============================
        public async Task UpdateDocumentAsync(int documentId, UpdateDocumentDto dto)
        {
            var document = await _documentRepository.GetByIdAsync(documentId)
                ?? throw new Exception("Document not found");

            _ = await _docTypeService.GetDocTypeByIdAsync(dto.DocTypeId)
                ?? throw new Exception("DocType not found");

            document.Title = dto.Title;
            document.DocTypeId = dto.DocTypeId;
            document.UpdatedById = dto.UpdatedById;

            if (dto.FileIds != null)
            {
                var existingFiles = await _fileService.GetFilesByDocumentIdAsync(documentId);
                var existingIds = existingFiles.Select(f => f.FileId).ToList();

                var toAdd = dto.FileIds.Except(existingIds);
                var toRemove = existingIds.Except(dto.FileIds);

                // DELETE removed files (DB + disk)
                foreach (var fileId in toRemove)
                    await _fileService.DeleteFile(fileId);

                // Attach new files
                foreach (var fileId in toAdd)
                    await _fileService.AssignDocumentAsync(fileId, documentId);
            }

            await _documentRepository.UpdateAsync(document);
        }

        // ===============================
        // DELETE
        // ===============================
        public async Task DeleteDocumentAsync(int documentId)
        {
            var files = await _fileService.GetFilesByDocumentIdAsync(documentId);

            // DELETE ALL FILES
            foreach (var file in files)
                await _fileService.DeleteFile(file.FileId);

            await _documentRepository.DeleteAsync(documentId);
        }

        // ===============================
        // GET BY USER
        // ===============================
        public async Task<List<GetDocumentDto>> GetDocumentsByUserIdAsync(string userId)
        {
            var documents = await _documentRepository.GetDocumentsByUserIdAsync(userId);

            return [.. documents.Select(d => new GetDocumentDto
            {
                DocumentId = d.DocumentId,
                Title = d.Title,
                DocTypeId = d.DocTypeId,
                FileIds = d.FileIds ?? [],
                CreatedDate = d.CreatedDate
            })];
        }
    }
}
