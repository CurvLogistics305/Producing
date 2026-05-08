using Microsoft.EntityFrameworkCore;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports;
using ProducingAPI.Core.Domain.DTOs.Entities.Reports.QueryParameters;
using ProducingAPI.Core.Domain.DTOs.Responses;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;
using ProducingAPI.Infrastructure.Database;
using ProducingAPI.Infrastructure.Extensions.Queryables;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Reports;
using ProducingAPI.Infrastructure.Repositories.Implementations.Generic;
using System.Linq.Expressions;

namespace ProducingAPI.Infrastructure.Implementations.Repositories.Entities.Reports
{
    public class ReportRepository(ApplicationDbContext context) : BaseRepository<Report>(context), IReportRepository
    {
        public async Task<Report> GetReportWithDetailsAsync(int reportId)
        {
            return await _context.Reports
                .Include(r => r.Filters)
                .Include(r => r.Templates)
                .Include(r => r.Permissions)
                .Include(r => r.Versions)
                .Include(r => r.Executions)
                .FirstOrDefaultAsync(r => r.ReportId == reportId);
        }

        public async Task<PaginatedResult<GetReportDto>> GetReportsPaginatedAsync(ReportQueryParameters parameters)
        {
            var query = _context.Reports.AsQueryable();

            // Filtering
            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                var term = parameters.SearchTerm.Trim().ToLower();
                query = query.Where(r =>
                    r.Name.ToLower().Contains(term) ||
                    (r.Description ?? "").ToLower().Contains(term) ||
                    (r.Category ?? "").ToLower().Contains(term)
                );
            }

            if (!string.IsNullOrWhiteSpace(parameters.Category))
                query = query.Where(r => r.Category == parameters.Category);

            if (parameters.IsActive.HasValue)
                query = query.Where(r => r.IsActive == parameters.IsActive.Value);

            // Sorting
            var sortMap = new Dictionary<string, Expression<Func<Report, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Name"] = r => r.Name,
                ["Category"] = r => r.Category,
                ["CreatedDate"] = r => r.CreatedDate,
                ["LastUpdatedOn"] = r => r.LastUpdatedOn
            };

            Expression<Func<Report, GetReportDto>> projection = r => new GetReportDto
            {
                ReportId = r.ReportId,
                Name = r.Name,
                Category = r.Category,
                Description = r.Description,
                DataSource = r.DataSource,
                DataSourceType = r.DataSourceType,
                OutputType = r.OutputType,
                IsActive = r.IsActive,

                CreatedById = r.CreatedById,
                UpdatedById = r.UpdatedById,
                CreatedDate = r.CreatedDate,
                LastUpdatedOn = r.LastUpdatedOn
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
    }
}
