using ProducingAPI.Core.Domain.DTOs.Entities.Groups.Permission;

namespace ProducingAPI.Core.Services.Entities.Interfaces.Groups
{
    public interface IPermissionService
    {
        Task<List<GetPermissionDto>> GetAllPermissionsAsync();
        Task<GetPermissionDto> GetPermissionByIdAsync(int permissionId);
        Task UpdatePermissionAsync(int permissionId, UpdatePermissionDto permissionDto);
        Task<int> CreatePermissionAsync(CreatePermissionDto permissionDto);
        Task DeletePermissionAsync(int permissionId);
    }
}
