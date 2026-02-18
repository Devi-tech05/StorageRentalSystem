using System.Data.Common;
using Warehouse.DTO.Main;

namespace Warehouse.Repository;

public class UserRepository : BaseRepository<UserDto>
{
    public UserRepository(DbConnection connection) : base(connection, "Users")
    {
    }
}