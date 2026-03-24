using System.Linq.Expressions;
using Warehouse.DTO.Lookups;
using Warehouse.DTO.Users;

namespace Warehouse.Service.Services;

public interface IUserService
{
    int InsertWithEmployee(UserDto user, EmployeeDto employee);
    void Insert(UserDto user);
    void Update(UserDto user);
    void UpdateEmployee(EmployeeDto employee);
    void Delete(int employeeId);
    void DeleteWithEmployee(int employeeId);
    void AssignUserToEmployee(int userId, int employeeId);
    UserDto? Login(string username, byte[] passwordHash);
    IEnumerable<LoginHistoryDto> GetLoginHistory(int employeeId);
    void AssignRole(int employeeId, int roleId);
    void UnassignRole(int employeeId, int roleId);
    bool HasPermission(int employeeId, int permissionId);
    IEnumerable<PermissionDto> GetPermissions(int employeeId);
    IEnumerable<RoleDto> GetRoles(int employeeId);
}