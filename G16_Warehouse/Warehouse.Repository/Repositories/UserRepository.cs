using Dapper;
using System.Data;
using System.Data.Common;
using Warehouse.DTO.Users;
using Warehouse.Repository.Interfaces;

namespace Warehouse.Repository.Repositories;

internal class UserRepository(DbConnection connection, Func<DbTransaction?> transaction) : BaseRepository<UserDto>(connection, transaction), IUserRepository
{
}