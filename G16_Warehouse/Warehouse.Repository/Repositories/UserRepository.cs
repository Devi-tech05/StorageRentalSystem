using System.Data.Common;
using Warehouse.DTO.Main;

namespace Warehouse.Repository.Repositories;

public class UserRepository : BaseRepository<UserDto>, IUserRepository
{
    public UserRepository(DbConnection connection) : base(connection)
    {
    }

    public bool IsLoginUnique(string login)
    {
        throw new NotImplementedException();
    }
}