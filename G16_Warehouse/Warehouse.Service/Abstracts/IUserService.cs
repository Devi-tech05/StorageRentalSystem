using System.Linq.Expressions;
using Warehouse.DTO.Lookups;
using Warehouse.DTO.Users;

namespace Warehouse.Service.Abstracts;

//Todo: We should have Employee to User relation one-to-one. Primary table is Employee, and User is dependent. So when we delete Employee, User should be deleted as well.
public interface IUserService
{
    int RegisterEmployee(UserDto user, EmployeeDto employee);
    void Update(UserDto user);
    void UpdateEmployee(EmployeeDto employee);
    void Delete(int userId);
    void DeleteWithEmployee(int userId);
    void AssignUserToEmployee(int userId);
    UserDto? Login(string username, byte[] passwordHash);
    bool Logout(int userId);
    IEnumerable<LoginHistoryDto> GetLoginHistory(int userId);
}