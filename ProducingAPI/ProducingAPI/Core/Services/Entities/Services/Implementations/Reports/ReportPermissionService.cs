using ProducingAPI.Core.Domain.DTOs.Entities.Reports.ReportPermission;
using ProducingAPI.Core.Domain.Entities.BusinessEntity.Reports;
using ProducingAPI.Core.Services.Entities.Interfaces.Reports;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Reports;

namespace ProducingAPI.Core.Services.Entities.Implementations.Reports
{
    public class ReportPermissionService(IReportPermissionRepository permissionRepository) : IReportPermissionService
    {
        private readonly IReportPermissionRepository _permissionRepository = permissionRepository;

        public async Task<GetReportPermissionDto> GetByIdAsync(int id)
        {
            var permission = await _permissionRepository.GetByIdAsync(id)
                ?? throw new Exception("Report permission not found");

            return new GetReportPermissionDto
            {
                ReportPermissionId = permission.ReportPermissionId,
                ReportId = permission.ReportId,
                UserId = permission.UserId,
                RoleNamesCsv = permission.RoleNamesCsv,
                PermissionType = permission.PermissionType,
                IsGranted = permission.IsGranted
            };
        }

        public async Task<IEnumerable<GetReportPermissionDto>> GetByReportIdAsync(int reportId)
        {
            var permissions = await _permissionRepository.FindAsync(p => p.ReportId == reportId);
            return permissions.Select(p => new GetReportPermissionDto
            {
                ReportPermissionId = p.ReportPermissionId,
                ReportId = p.ReportId,
                UserId = p.UserId,
                RoleNamesCsv = p.RoleNamesCsv,
                PermissionType = p.PermissionType,
                IsGranted = p.IsGranted
            });
        }

        public async Task<int> CreateAsync(CreateReportPermissionDto dto)
        {
            var permission = new ReportPermission
            {
                ReportId = dto.ReportId,
                UserId = dto.UserId,
                RoleNamesCsv = dto.RoleNamesCsv,
                PermissionType = dto.PermissionType,
                IsGranted = dto.IsGranted
            };

            await _permissionRepository.AddAsync(permission);
            return permission.ReportPermissionId;
        }

        public async Task UpdateAsync(int id, UpdateReportPermissionDto dto)
        {
            var permission = await _permissionRepository.GetByIdAsync(id)
                ?? throw new Exception("Report permission not found");

            permission.UserId = dto.UserId;
            permission.RoleNamesCsv = dto.RoleNamesCsv;
            permission.PermissionType = dto.PermissionType;
            permission.IsGranted = dto.IsGranted;

            await _permissionRepository.UpdateAsync(permission);
        }

        public async Task DeleteAsync(int id)
        {
            await _permissionRepository.DeleteAsync(id);
        }
    }
}
