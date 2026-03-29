using Dapper;
using System.Data;
using System.Data.Common;
using Warehouse.DTO.Users;
using Warehouse.Repository.Interfaces;

namespace Warehouse.Repository.Repositories;

internal class UserRepository(DbConnection connection, Func<DbTransaction?> transaction) : BaseRepository<UserDto>(connection, transaction), IUserRepository
{
    private readonly DbConnection _connection = connection;
    private readonly Func<DbTransaction?> _transaction = transaction;

    public UserDto? Login(string username, string password) 
    {
        var parameters = new DynamicParameters();
        parameters.Add("@Username", username);
        parameters.Add("@Password", password);

        return _connection.QueryFirstOrDefault<UserDto>(
            "udp_UserLogin",
            parameters,
            transaction: _transaction(),
            commandType: CommandType.StoredProcedure);
    }
}