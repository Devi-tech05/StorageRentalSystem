using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse.DTO.Records.Lookups
{
    public record PermissionRecord(
     int PermissionId,
     string Name,
     short PermissionKey,
     string? Description,
     DateTime CreateDate,
     DateTime? UpdateDate,
     bool IsDeleted
 );
}
