using System.Data;
using System.Data.Common;
using System.Linq.Expressions;
using Dapper;
using Warehouse.Extension;
using Warehouse.Extension.Attributes;

namespace Warehouse.Repository;

public abstract class BaseRepository<T> where T : class
{
    protected readonly DbConnection _connection;
    private readonly string _entityName;
    private readonly string _tableName;

    protected BaseRepository(DbConnection connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        _entityName = typeof(T).Name.Replace("Dto", string.Empty);

        var attr = typeof(T).GetCustomAttributes(typeof(DbTableAttribute), inherit: true)
            .FirstOrDefault() as DbTableAttribute;
        _tableName = attr!.TableName;
    }
    public T? Get(object id)
    {
        ArgumentException.ThrowIfNullOrEmpty(id.ToString(), nameof(id));

        return _connection.QueryFirstOrDefault<T>($"udp_Get{_tableName}", new { Id = id }, commandType: CommandType.StoredProcedure);
    }

    public IEnumerable<T> Load(Expression<Func<T, bool>> load)
    {
        var (whereQuery, parameters) = ExpressionBuilder.Build(load);
        var sql = $"SELECT * FROM {_tableName} WHERE {whereQuery}";
        var dynamicParameters = new DynamicParameters(parameters);

        return _connection.Query<T>(sql, dynamicParameters);
    }

    public int Insert(T entity)
    {
        var properties = typeof(T).GetProperties();
        var parameters = new DynamicParameters();

        foreach (var property in properties)
        {
            if (Attribute.IsDefined(property, typeof(IgnoreForInsertAttribute))) 
                continue;
            var val = property.GetValue(entity);
            parameters.Add($"@{property.Name}", val);
        }

        parameters.Add($"@{_entityName}Id", dbType: DbType.Int32, direction: ParameterDirection.Output);
        _connection.Execute($"udp_Insert{_entityName}", parameters, commandType: CommandType.StoredProcedure);

        return parameters.Get<int>($"@{_entityName}Id");
    }

    public void Update(T entity)
    {
        var properties = typeof(T).GetProperties();
        var parameters = new DynamicParameters();

        foreach (var property in properties)
        {
            if (Attribute.IsDefined(property, typeof(IgnoreForUpdateAttribute))) 
                continue;
            parameters.Add($"@{property.Name}", property.GetValue(entity));
        }

        _connection.Execute($"udp_Update{_entityName}", parameters, commandType: CommandType.StoredProcedure);
    }

    public void Delete(object id) =>
        _connection.Execute($"udp_Delete{_entityName}", new { id }, commandType: CommandType.StoredProcedure);
}