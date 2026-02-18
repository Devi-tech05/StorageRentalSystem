using System.Data.Common;
using System.Diagnostics.Contracts;
using Warehouse.DTO.Main;

namespace Warehouse.Repository;

public class ContractRepository : BaseRepository<ContractDto>
{
    public ContractRepository(DbConnection connection) : base(connection, "Contracts")
    {
    }
}