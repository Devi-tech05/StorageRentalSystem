using Dapper;
using System.Data;
using System.Data.Common;
using Warehouse.DTO.Main;

namespace Warehouse.Repository;

public abstract class BaseRepository<T> where T : class
{
    protected readonly DbConnection _connection;
    private readonly string _entityName;
    private readonly string _entityPluralName;

    protected BaseRepository(DbConnection connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        _entityName = typeof(T).Name.Replace("Repository", string.Empty);
        _entityPluralName = _entityName + "s";
    }

    public T? Get(object id)
    {
        var sql = $"SELECT * FROM {_entityPluralName} WHERE {_entityName}Id = @Id";
        return _connection.QueryFirstOrDefault<T>(sql, new { CategoryId = id });
    }
}

public sealed class CategoryRepository
{
    private readonly DbConnection _connection;

    public CategoryRepository(DbConnection connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
    }

    public CategoryDto? Get(object id)
    {
        const string sql = "SELECT * FROM Categories where CategoryId = @Id";
        return _connection.QueryFirstOrDefault<CategoryDto>(sql, new { Id = id });
    }

    public IEnumerable<CategoryDto> GetAll(Func<CategoryDto, bool> predicate)
    {
        const string sql = "SELECT * FROM Categories";
        return _connection.Query<CategoryDto>(sql).Where(predicate);

        /*using var command = _connection.CreateCommand();
        command.CommandText = "select * from Categories";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var category = new CategoryDto
            {
                CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                CreateDate = reader.GetDateTime(reader.GetOrdinal("CreateDate")),
                UpdateDate = reader.IsDBNull(reader.GetOrdinal("UpdateDate")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdateDate")),
                IsDeleted = reader.GetBoolean(reader.GetOrdinal("IsDeleted"))
            };
            if (predicate(category))
            {
                yield return category;
            }
        }*/
    }

    public async IAsyncEnumerable<CategoryDto> GetAllAsync(Func<CategoryDto, bool> predicate)
    {
        await using var command = _connection.CreateCommand();
        command.CommandText = "select * from Categories";

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var category = new CategoryDto
            {
                CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
                CategoryName = reader.GetString(reader.GetOrdinal("CategoryName")),
                CreateDate = reader.GetDateTime(reader.GetOrdinal("CreateDate")),
                UpdateDate = reader.IsDBNull(reader.GetOrdinal("UpdateDate")) ? null : reader.GetDateTime(reader.GetOrdinal("UpdateDate")),
                IsDeleted = reader.GetBoolean(reader.GetOrdinal("IsDeleted"))
            };
            if (predicate(category))
            {
                yield return category;
            }
        }
    }

    public int Insert(CategoryDto category)
    {
        throw new NotImplementedException();
    }

    public void Update(CategoryDto category)
    {
        throw new NotImplementedException();
    }

    public void Delete(object id) => 
        _connection.Execute("udp_DeleteCategory", new { id }, commandType: CommandType.StoredProcedure);
}