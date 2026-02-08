using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse.DTO.Records.Lookups
{
    public record CityRecord(
    int CityId,
    int RegionId,
    string Name,
    DateTime CreateDate,
    DateTime? UpdateDate,
    bool IsDeleted
);
}
