using Warehouse.DTO.Users;

namespace Warehouse.Service.Services.Abstracts
{
    public interface IAuthorizationService
    {
        UserDto? Login(string username, string password);
    }
}
