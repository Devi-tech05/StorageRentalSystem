using System.Linq.Expressions;
using Warehouse.DTO.Lookups;
using Warehouse.DTO.Users;

namespace Warehouse.Service.Services;

public interface IUserService
{
    int ResgistrateEmployee(UserDto user, EmployeeDto employee);
    void Update(UserDto user);
    void UpdateEmployee(EmployeeDto employee);
    void Delete(int userId);
    void DeleteWithEmployee(int userId);
    void AssignUserToEmployee(int userId);
    UserDto? Login(string username, byte[] passwordHash);
    IEnumerable<LoginHistoryDto> GetLoginHistory(int userId);
}