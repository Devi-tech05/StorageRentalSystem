using System.Data.Common;
using Warehouse.DTO.Main;
using Warehouse.Extension.Attributes;

namespace Warehouse.Repository;

public sealed class CategoryRepository : BaseRepository<CategoryDto>
{
    public CategoryRepository(DbConnection connection) : base(connection)
    {
    } 
}