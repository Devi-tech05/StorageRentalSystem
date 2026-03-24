using System.Linq.Expressions;
using Warehouse.DTO.Users;

namespace Warehouse.Service.Services;

public interface IUserService
{
    int InsertWithEmployee(UserDto user, EmployeeDto employee);
    void Insert(UserDto user);
    void Update(UserDto user);
    void Delete(int employeeId);
    void DeleteWithEmployee(int employeeId);
    void UpdateEmployee(EmployeeDto employee);
    UserDto? Login(string username, byte[] passwordHash);
    void RecordLogin(int employeeId);
    IEnumerable<LoginHistoryDto> GetLoginHistory(int employeeId);
    UserDto? GetById(int employeeId);
    IEnumerable<UserDto> Load(Expression<Func<UserDto, bool>> expression);
}