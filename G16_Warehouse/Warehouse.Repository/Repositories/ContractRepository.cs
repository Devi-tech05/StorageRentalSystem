using System.Data.Common;
using Warehouse.DTO.Main;

namespace Warehouse.Repository.Repositories;

public class ContractRepository : BaseRepository<ContractDto>
{
    public ContractRepository(DbConnection connection) : base(connection)
    {
    }
}