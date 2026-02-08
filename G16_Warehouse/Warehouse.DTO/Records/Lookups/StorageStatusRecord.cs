using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse.DTO.Records.Lookups
{
    public record StorageStatusRecord(
    int StorageStatusId,
    string Name,
    DateTime CreateDate,
    DateTime? UpdateDate,
    bool IsDeleted
);
}
