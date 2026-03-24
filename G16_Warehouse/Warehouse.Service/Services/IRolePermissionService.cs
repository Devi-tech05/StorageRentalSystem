using Warehouse.DTO.Lookups;

namespace Warehouse.Service.Services;

public interface IRolePermissionService
{
    int InsertRole(RoleDto dto);
    void UpdateRole(RoleDto dto);
    void DeleteRole(int roleId);

    int InsertPermission(PermissionDto dto);
    void UpdatePermission(PermissionDto dto);
    void DeletePermission(int permissionId);

    void AssignPermissionToRole(int roleId, int permissionId);
    void UnassignPermissionFromRole(int roleId, int permissionId);
    void AssignRoleToUser(int userId, int roleId);
    void UnassignRoleFromUser(int userId, int roleId);

    IEnumerable<PermissionDto> GetPermissionsByRole(int roleId);
    IEnumerable<RoleDto> GetRolesByUser(int userId);
    IEnumerable<PermissionDto> GetPermissionsByUser(int userId);
    bool UserHasPermission(int userId, int permissionId);
}
