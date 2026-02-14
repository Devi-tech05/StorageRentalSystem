using System.Data;
using System.Data.Common;
using Dapper;
using Warehouse.Extension;

namespace Warehouse.Repository;

public abstract class BaseRepository<T> where T : class
{
    protected readonly DbConnection _connection;
    private readonly string _entityName;
    private readonly string _entityPluralName;

    protected BaseRepository(DbConnection connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        _entityName = typeof(T).Name.Replace("Dto", string.Empty);
        _entityPluralName = _entityName.ToPlural();
    }

    // Todo: We need to use stored procedures for all operations to ensure consistency and security.
    public T? Get(object id)
    {
        ArgumentException.ThrowIfNullOrEmpty(id.ToString(), nameof(id));

        var sql = $"SELECT * FROM {_entityPluralName} WHERE {_entityName}Id = @Id";
        return _connection.QueryFirstOrDefault<T>(sql, new { Id = id });
    }

    // Todo: We need to use stored procedures for all operations to ensure consistency and security.
    // Todo: Add expression-based filtering for more complex queries.
    public IEnumerable<T> Load(string rowName, object value)
    {
        ArgumentException.ThrowIfNullOrEmpty(rowName, nameof(rowName));

        var sql = $"SELECT * FROM {_entityPluralName} WHERE {rowName} = @Value";
        return _connection.Query<T>(sql, new { Value = value });
    }

    public int Insert(T entity)
    {
        var properties = typeof(T).GetProperties();
        var parameters = new DynamicParameters();

        foreach (var property in properties)
        {
            // Skip properties marked with IgnoreForInsertAttribute.
            // We need to implement similar approach for Update method.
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
            var val = property.GetValue(entity);
            if (val == null || val is string s && string.IsNullOrWhiteSpace(s)) continue;
            parameters.Add($"@{property.Name}", val);
        }

        _connection.Execute($"udp_Update{_entityName}", parameters, commandType: CommandType.StoredProcedure);
    }

    public void Delete(object id) =>
        _connection.Execute($"udp_Delete{_entityName}", new { id }, commandType: CommandType.StoredProcedure);
}