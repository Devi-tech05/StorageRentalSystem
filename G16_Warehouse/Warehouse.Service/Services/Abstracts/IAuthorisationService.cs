using Warehouse.DTO.Users;

namespace Warehouse.Service.Services.Abstracts
{
    public interface IAuthorisationService
    {
        UserDto? Login(string username, string password);
    }
}
