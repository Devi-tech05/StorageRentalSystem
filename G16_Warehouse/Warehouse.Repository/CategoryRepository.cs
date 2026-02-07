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
        throw new NotImplementedException();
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
        throw new NotImplementedException();
    }
}