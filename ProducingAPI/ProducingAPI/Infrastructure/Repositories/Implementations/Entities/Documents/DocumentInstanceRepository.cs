using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentInstance.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Entities.Document.DocumentTemplate;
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
    public class DocumentInstanceRepository(ApplicationDbContext context)
                : BaseRepository<DocumentInstance>(context), IDocumentInstanceRepository
    {
        public async Task<PaginatedResult<GetDocumentInstanceDto>> GetInstancesPaginatedAsync(DocumentInstanceQueryParameters parameters)
        {
            var query = _context.DocumentInstances
                .Include(i => i.Template)
                .Include(i => i.File)
                .Include(i => i.CreatedBy)
                .Include(i => i.UpdatedBy)
                .AsQueryable();

            // Filters
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.ToLower();
                query = query.Where(i =>
                    i.Title.ToLower().Contains(term) ||
                    i.Status.ToLower().Contains(term) ||
                    i.Template.Name.ToLower().Contains(term)
                );
            }

            if (!string.IsNullOrWhiteSpace(parameters.Title))
                query = query.Where(i => i.Title.Contains(parameters.Title));

            if (!string.IsNullOrWhiteSpace(parameters.Status))
                query = query.Where(i => i.Status == parameters.Status);

            if (parameters.DocumentTemplateId.HasValue)
                query = query.Where(i => i.DocumentTemplateId == parameters.DocumentTemplateId);

            if (parameters.OrderId.HasValue)
                query = query.Where(i => i.OrderId == parameters.OrderId);

            if (parameters.CustomerId.HasValue)
                query = query.Where(i => i.CustomerId == parameters.CustomerId);

            if (parameters.CustomerCreditApplicationId.HasValue)
                query = query.Where(i => i.CustomerCreditApplicationId == parameters.CustomerCreditApplicationId);

            if (!string.IsNullOrEmpty(parameters.Mode))
                query = query.Where(i => i.Mode == parameters.Mode);

            // Sorting map
            var sortMap = new Dictionary<string, Expression<Func<DocumentInstance, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Title"] = i => i.Title,
                ["Status"] = i => i.Status,
                ["Mode"] = i => i.Mode,
                ["CreatedDate"] = i => i.CreatedDate,
                ["LastUpdatedOn"] = i => i.LastUpdatedOn
            };

            // Projection
            Expression<Func<DocumentInstance, GetDocumentInstanceDto>> projection = i => new GetDocumentInstanceDto
            {
                DocumentInstanceId = i.DocumentInstanceId,
                //DocumentTemplateId = i.DocumentTemplateId,
                Title = i.Title,
                DataJson = i.DataJson,
                RenderedHtml = i.RenderedHtml,
                FileId = i.FileId,
                Status = i.Status,
                OrderId = i.OrderId,
                ShipmentId = i.ShipmentId,
                CustomerId = i.CustomerId,
                CustomerCreditApplicationId = i.CustomerCreditApplicationId,
                UserId = i.UserId,

                //DocumentTemplate = new GetDocumentTemplateDto
                //{
                //    DocumentTemplateId = i.Template.DocumentTemplateId,
                //    Name = i.Template.Name,
                //    TemplateCode = i.Template.TemplateCode,
                //    Version = i.Template.Version
                //},

                FilePath = i.File.FilePath,

                CreatedDate = i.CreatedDate,
                LastUpdatedOn = i.LastUpdatedOn,

                CreatedById = i.CreatedById,
                CreatedBy = new GetUserDto
                {
                    UserId = i.CreatedBy.UserId,
                    FirstName = i.CreatedBy.FirstName,
                    LastName = i.CreatedBy.LastName,
                    Email = i.CreatedBy.Email
                },

                UpdatedById = i.UpdatedById,
                UpdatedBy = new GetUserDto
                {
                    UserId = i.UpdatedBy.UserId,
                    FirstName = i.UpdatedBy.FirstName,
                    LastName = i.UpdatedBy.LastName,
                    Email = i.UpdatedBy.Email
                },

                Mode = i.Mode,
                LastAccessedAt = i.LastAccessedAt
            };

            // Execute pagination
            return await query.PaginateAsync(
                parameters.PageNumber,
                parameters.PageSize,
                parameters.SortBy,
                parameters.SortDirection,
                sortMap,
                projection
            );
        }

        public Task<List<DocumentInstance>> GetByTemplateAsync(int templateId) =>
            _context.DocumentInstances
                .Include(x => x.File)
                .Where(x => x.DocumentTemplateId == templateId)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();

        public Task<List<DocumentInstance>> GetByOrderAsync(int orderId) =>
            _context.DocumentInstances
                .Include(x => x.File)
                .Where(x => x.OrderId == orderId)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();

        public async Task<List<DocumentInstance>> GetByCustomerCreditApplicationAsync(int creditApplicationId)
        {
            return await _context.DocumentInstances
                .Include(d => d.File)
                .Include(d => d.Template)
                .Where(d => d.CustomerCreditApplicationId == creditApplicationId)
                .OrderByDescending(d => d.CreatedDate)
                .ToListAsync();
        }
    }
}
