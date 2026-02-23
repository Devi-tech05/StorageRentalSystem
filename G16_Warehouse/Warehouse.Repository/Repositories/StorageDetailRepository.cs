using System.Data.Common;
using Warehouse.DTO.Main;

namespace Warehouse.Repository.Repositories;

public class StorageDetailRepository : BaseRepository<StorageDetailDto>
{
    public StorageDetailRepository(DbConnection connection) : base(connection)
    {
    }
}