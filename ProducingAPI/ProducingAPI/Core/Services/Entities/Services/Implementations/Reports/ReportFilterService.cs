using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportFilter;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;
using ProducingAPI.Core.Services.Entities.Interfaces.Reports;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Reports;

namespace ProducingAPI.Core.Services.Entities.Implementations.Reports
{
    public class ReportFilterService(IReportFilterRepository filterRepository) : IReportFilterService
    {
        private readonly IReportFilterRepository _filterRepository = filterRepository;

        public async Task<GetReportFilterDto> GetByIdAsync(int id)
        {
            var filter = await _filterRepository.GetByIdAsync(id)
                ?? throw new Exception("Filter not found");

            return new GetReportFilterDto
            {
                ReportFilterId = filter.ReportFilterId,
                ReportId = filter.ReportId,
                Name = filter.Name,
                Label = filter.Label,
                Type = filter.Type,
                IsRequired = filter.IsRequired,
                DefaultValue = filter.DefaultValue,
                DataSource = filter.DataSource,
                DisplayOrder = filter.DisplayOrder
            };
        }

        public async Task<IEnumerable<GetReportFilterDto>> GetByReportIdAsync(int reportId)
        {
            var filters = await _filterRepository.FindAsync(f => f.ReportId == reportId);
            return filters.Select(f => new GetReportFilterDto
            {
                ReportFilterId = f.ReportFilterId,
                ReportId = f.ReportId,
                Name = f.Name,
                Label = f.Label,
                Type = f.Type,
                IsRequired = f.IsRequired,
                DefaultValue = f.DefaultValue,
                DataSource = f.DataSource,
                DisplayOrder = f.DisplayOrder
            });
        }

        public async Task<int> CreateAsync(CreateReportFilterDto dto)
        {
            var filter = new ReportFilter
            {
                ReportId = dto.ReportId,
                Name = dto.Name,
                Label = dto.Label,
                Type = dto.Type,
                IsRequired = dto.IsRequired,
                DefaultValue = dto.DefaultValue,
                DataSource = dto.DataSource,
                DisplayOrder = dto.DisplayOrder
            };

            await _filterRepository.AddAsync(filter);
            return filter.ReportFilterId;
        }

        public async Task UpdateAsync(int id, UpdateReportFilterDto dto)
        {
            var filter = await _filterRepository.GetByIdAsync(id)
                ?? throw new Exception("Filter not found");

            filter.Name = dto.Name;
            filter.Label = dto.Label;
            filter.Type = dto.Type;
            filter.IsRequired = dto.IsRequired;
            filter.DefaultValue = dto.DefaultValue;
            filter.DataSource = dto.DataSource;
            filter.DisplayOrder = dto.DisplayOrder;

            await _filterRepository.UpdateAsync(filter);
        }

        public async Task DeleteAsync(int id)
        {
            await _filterRepository.DeleteAsync(id);
        }
    }
}
