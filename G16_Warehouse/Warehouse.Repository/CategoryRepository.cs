using Dapper;
using System.Data;
using System.Data.Common;
using Warehouse.DTO.Main;

namespace Warehouse.Repository;

public sealed class CategoryRepository
{
    private readonly DbConnection _connection;

    public CategoryRepository(DbConnection connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
    }

    public CategoryDto? Get(object id)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<CategoryDto> GetAll(object indicator)
    {
       throw new NotImplementedException();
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