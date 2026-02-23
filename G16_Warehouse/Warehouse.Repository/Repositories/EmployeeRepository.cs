using System.Data.Common;
using Warehouse.DTO.Main;

namespace Warehouse.Repository.Repositories;

public class EmployeeRepository : BaseRepository<EmployeeDto>
{
    public EmployeeRepository(DbConnection connection) : base(connection)
    {
    }
}