using Dapper;
using System.Data;
using System.Data.Common;
using Warehouse.DTO.Main;
using Warehouse.Repository.Interfaces;

namespace Warehouse.Repository.Repositories;

internal class UserRepository(DbConnection connection, Func<DbTransaction?> transaction) : BaseRepository<UserDto>(connection, transaction), IUserRepository
{
    private readonly DbConnection? _connection = connection ?? throw new ArgumentNullException(nameof(connection));
    private readonly Func<DbTransaction?> _transactionProvider = transaction ??  throw new ArgumentNullException(nameof(transaction));

    public override int Insert(UserDto entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var parameters = new DynamicParameters();
        parameters.Add("@EmployeeId", entity.EmployeeId, DbType.Int32, ParameterDirection.InputOutput);
        parameters.Add("@Username", entity.Username, DbType.String);
        parameters.Add("@Password", entity.Password, DbType.Binary);

        _connection!.Execute(
            "udp_InsertUser",
            parameters,
            transaction: _transactionProvider(),
            commandType: CommandType.StoredProcedure);

        return parameters.Get<int>("@EmployeeId");
    }

    public override void Update(UserDto entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var parameters = new DynamicParameters();
        parameters.Add("@EmployeeId", entity.EmployeeId, DbType.Int32);
        parameters.Add("@Username", entity.Username, DbType.String);
        parameters.Add("@Password", entity.Password, DbType.Binary);

        _connection!.Execute(
            "udp_UpdateUser",
            parameters,
            transaction: _transactionProvider(),
            commandType: CommandType.StoredProcedure
        );
    }
}