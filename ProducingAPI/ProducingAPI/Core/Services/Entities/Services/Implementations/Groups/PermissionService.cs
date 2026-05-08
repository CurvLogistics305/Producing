using ProducingAPI.Core.Domain.DTOs.Entities.Groups.Permission;
using ProducingAPI.Core.Domain.Entities.Global.Groups;
using ProducingAPI.Core.Services.Entities.Interfaces.Groups;
using ProducingAPI.Infrastructure.Interfaces.Repositories.Entities.Groups;

namespace ProducingAPI.Core.Services.Entities.Implementations.Groups
{
    public class PermissionService(IPermissionRepository permissionRepository) : IPermissionService
    {
        private readonly IPermissionRepository _permissionRepository = permissionRepository;

        public async Task<GetPermissionDto> GetPermissionByIdAsync(int permissionId)
        {
            var permission = await _permissionRepository.GetByIdAsync(permissionId);

            return new GetPermissionDto
            {
                PermissionId = permission.PermissionId,
                Name = permission.Name
            };
        }

        public async Task<List<GetPermissionDto>> GetAllPermissionsAsync()
        {
            var permissions = await _permissionRepository.GetAllAsync();

            return permissions.Select(p => new GetPermissionDto
            {
                PermissionId = p.PermissionId,
                Name = p.Name,
            }).ToList();
        }

        public async Task<int> CreatePermissionAsync(CreatePermissionDto permissionDto)
        {
            var permission = new Permission
            {
                Name = permissionDto.Name
            };

            await _permissionRepository.AddAsync(permission);

            return permission.PermissionId;
        }

        public async Task UpdatePermissionAsync(int permissionId, UpdatePermissionDto permissionDto)
        {
            var permission = await _permissionRepository.GetByIdAsync(permissionId) ??
                throw new Exception("Permission not found");

            permission.Name = permissionDto.Name;

            await _permissionRepository.UpdateAsync(permission);
        }

        public async Task DeletePermissionAsync(int permissionId)
        {
            await _permissionRepository.DeleteAsync(permissionId);
        }
    }
}
