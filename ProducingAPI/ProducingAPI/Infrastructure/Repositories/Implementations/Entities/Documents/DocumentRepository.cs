using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.DTOs.Entities.Document;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocType;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.User;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Documents;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Extensions.Queryables;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using ProducingAPI.Infrastructure.Repositories.Interfaces.Entities.Documents;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Repositories.Implementations.Entities.Documents
{
    public class DocumentRepository(ApplicationDbContext context)
        : BaseRepository<Document>(context), IDocumentRepository
    {
        public async Task<List<Document>> SearchAsync(string query, int take = 5)
        {
            if (string.IsNullOrWhiteSpace(query))
                return [];

            var term = query.Trim();

            return await _context.Documents
                .AsNoTracking()
                .Include(d => d.DocType)
                .Include(d => d.Files)
                .Include(d => d.CreatedBy)
                .Where(d =>
                    (d.Title != null && d.Title.Contains(term)) ||

                    (d.DocType != null && d.DocType.Type.Contains(term)) ||

                    (d.CreatedBy != null &&
                        ((d.CreatedBy.FirstName + " " + d.CreatedBy.LastName).Contains(term) ||
                         d.CreatedBy.Email.Contains(term))) ||

                    // File name search
                    d.Files.Any(f => f.FileName.Contains(term))
                )
                .OrderByDescending(d => d.CreatedDate)
                .Take(take)
                .ToListAsync();
        }

        public async Task<GetDocumentDto?> GetDocumentDetailsByIdAsync(int documentId)
        {
            return await _context.Documents
                .AsNoTracking()
                .Where(d => d.DocumentId == documentId)
                .Select(d => new GetDocumentDto
                {
                    DocumentId = d.DocumentId,
                    Title = d.Title,

                    DocTypeId = d.DocTypeId,
                    DocType = d.DocType == null ? null : new GetDocTypeDto
                    {
                        DocTypeId = d.DocType.DocTypeId,
                        Type = d.DocType.Type,
                        Description = d.DocType.Description
                    },

                    FileIds = d.Files.Select(f => f.FileId).ToList(),
                    FileCount = d.Files.Count(),

                    CreatedDate = d.CreatedDate,
                    LastUpdatedOn = d.LastUpdatedOn,

                    CreatedById = d.CreatedById,
                    CreatedBy = d.CreatedBy == null ? null : new GetUserDto
                    {
                        UserId = d.CreatedBy.UserId,
                        FirstName = d.CreatedBy.FirstName,
                        LastName = d.CreatedBy.LastName,
                        Email = d.CreatedBy.Email,
                        Title = d.CreatedBy.Title,
                        AvatarUrl = d.CreatedBy.AvatarUrl
                    },

                    UpdatedById = d.UpdatedById,
                    UpdatedBy = d.UpdatedBy == null ? null : new GetUserDto
                    {
                        UserId = d.UpdatedBy.UserId,
                        FirstName = d.UpdatedBy.FirstName,
                        LastName = d.UpdatedBy.LastName,
                        Email = d.UpdatedBy.Email,
                        Title = d.UpdatedBy.Title,
                        AvatarUrl = d.UpdatedBy.AvatarUrl
                    }
                })
                .FirstOrDefaultAsync();
        }

        public async Task<PaginatedResult<GetDocumentDto>> GetDocumentsPaginatedAsync(DocumentQueryParameters parameters)
        {
            var query = _context.Documents
                .AsNoTracking()
                .AsQueryable();

            // SEARCH
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.Trim();

                query = query.Where(d =>
                    d.Title.Contains(term) ||
                    (d.DocType != null && d.DocType.Type.Contains(term)) ||
                    (d.CreatedBy != null && (d.CreatedBy.FirstName + " " + d.CreatedBy.LastName).Contains(term)) ||
                    (d.UpdatedBy != null && (d.UpdatedBy.FirstName + " " + d.UpdatedBy.LastName).Contains(term))
                );
            }

            // FILTERS
            if (!string.IsNullOrWhiteSpace(parameters.Title))
                query = query.Where(d => d.Title.Contains(parameters.Title));

            if (parameters.DocTypeId.HasValue)
                query = query.Where(d => d.DocTypeId == parameters.DocTypeId.Value);

            // SORTING
            var sortMap = new Dictionary<string, Expression<Func<Document, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Title"] = d => d.Title,
                ["CreatedDate"] = d => d.CreatedDate,
                ["LastUpdatedOn"] = d => d.LastUpdatedOn,
                ["DocTypeId"] = d => d.DocTypeId,
                ["CreatedBy"] = d => d.CreatedBy.LastName ?? string.Empty,
                ["UpdatedBy"] = d => d.UpdatedBy.LastName ?? string.Empty,
                ["DocType"] = d => d.DocType.Type ?? string.Empty
            };

            // PROJECTION
            Expression<Func<Document, GetDocumentDto>> projection = d => new GetDocumentDto
            {
                DocumentId = d.DocumentId,
                Title = d.Title,

                DocTypeId = d.DocTypeId,
                DocType = d.DocType == null ? null : new GetDocTypeDto
                {
                    DocTypeId = d.DocType.DocTypeId,
                    Type = d.DocType.Type,
                    Description = d.DocType.Description
                },

                FileIds = d.Files.Select(f => f.FileId).ToList(),
                FileCount = d.Files.Count(),

                CreatedDate = d.CreatedDate,
                LastUpdatedOn = d.LastUpdatedOn,

                CreatedById = d.CreatedById,
                CreatedBy = d.CreatedBy == null ? null : new GetUserDto
                {
                    UserId = d.CreatedBy.UserId,
                    FirstName = d.CreatedBy.FirstName,
                    LastName = d.CreatedBy.LastName,
                    Email = d.CreatedBy.Email,
                    Title = d.CreatedBy.Title,
                    AvatarUrl = d.CreatedBy.AvatarUrl
                },

                UpdatedById = d.UpdatedById,
                UpdatedBy = d.UpdatedBy == null ? null : new GetUserDto
                {
                    UserId = d.UpdatedBy.UserId,
                    FirstName = d.UpdatedBy.FirstName,
                    LastName = d.UpdatedBy.LastName,
                    Email = d.UpdatedBy.Email,
                    Title = d.UpdatedBy.Title,
                    AvatarUrl = d.UpdatedBy.AvatarUrl
                }
            };

            return await query.PaginateAsync(
                pageNumber: parameters.PageNumber,
                pageSize: parameters.PageSize,
                sortBy: parameters.SortBy,
                sortDirection: parameters.SortDirection,
                sortSelectors: sortMap,
                projection: projection
            );
        }

        public async Task<List<GetDocumentDto>> GetDocumentsByUserIdAsync(string userId)
        {
            return await _context.Documents
                .AsNoTracking()
                .Where(d => d.CreatedById == userId)
                .Select(d => new GetDocumentDto
                {
                    DocumentId = d.DocumentId,
                    Title = d.Title,

                    DocTypeId = d.DocTypeId,
                    DocType = d.DocType == null ? null : new GetDocTypeDto
                    {
                        DocTypeId = d.DocType.DocTypeId,
                        Type = d.DocType.Type,
                        Description = d.DocType.Description
                    },

                    FileIds = d.Files.Select(f => f.FileId).ToList(),
                    FileCount = d.Files.Count(),

                    CreatedDate = d.CreatedDate,
                    LastUpdatedOn = d.LastUpdatedOn
                })
                .ToListAsync();
        }
    }
}
