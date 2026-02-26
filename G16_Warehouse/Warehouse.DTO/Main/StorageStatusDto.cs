using Warehouse.Extension.Attributes;

namespace Warehouse.DTO.Main;

[DbTable("StorageStatuses")]
public sealed class StorageStatusDto
{
    [IgnoreForInsert]
    public int? StorageStatusId { get; set; }
    public string Name { get; set; } = default!;
    [IgnoreForInsert]
    [IgnoreForUpdate]
    public DateTime? CreateDate { get; set; }
    [IgnoreForInsert]
    [IgnoreForUpdate]
    public DateTime? UpdateDate { get; set; }
    [IgnoreForInsert]
    [IgnoreForUpdate]
    public bool? IsDeleted { get; set; }
}
