using Warehouse.DTO.Users;

namespace Warehouse.Repository.Interfaces;

public interface IUserRepository : IBaseRepository<UserDto>
{
    UserDto? Login(string username, string password);
}