using System.Data.Common;
using Warehouse.DTO.Main;

namespace Warehouse.Repository.Repositories;

public class ContractDetailRepository : BaseRepository<ContractDetailDto>
{
    public ContractDetailRepository(DbConnection connection) : base(connection)
    {
    }
}