using System.Data;
using System.Data.Common;
using Warehouse.DTO;

namespace Warehouse.Repository;

public sealed class CategoryRepository
{
    private readonly DbConnection _connection;

    public CategoryRepository(DbConnection connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
    }

    public CategoryDTO? Get(object id)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<CategoryDTO> Search(Func<CategoryDTO, bool> predicate)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = "select * from Categories";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var category = new CategoryDTO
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

    public async IAsyncEnumerable<CategoryDTO> SearchAsync(Func<CategoryDTO, bool> predicate)
    {
        await using var command = _connection.CreateCommand();
        command.CommandText = "select * from Categories";
        await _connection.OpenAsync();

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var category = new CategoryDTO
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

    public int Insert(CategoryDTO category)
    {
        throw new NotImplementedException();
    }

    public void Update(CategoryDTO category)
    {
        throw new NotImplementedException();
    }

    public void Delete(object id)
    {
        var command = _connection.CreateCommand();
        command.CommandText = "delete from Categories where CategoryId = @Id";

        var parameter = command.CreateParameter();
        parameter.ParameterName = "@Id";
        parameter.Value = id;

        command.Parameters.Add(parameter);
        command.ExecuteNonQuery();
    }
}