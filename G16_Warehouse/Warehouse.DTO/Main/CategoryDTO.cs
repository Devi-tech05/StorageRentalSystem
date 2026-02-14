using Warehouse.Extension;

namespace Warehouse.DTO.Main;

public sealed class CategoryDto
{
    [IgnoreForInsert]
    public int? CategoryId { get; set; }
    public string CategoryName { get; set; } = null!;
    public DateTime? CreateDate { get; set; } // nullable
    public DateTime? UpdateDate { get; set; }
    public bool? IsDeleted { get; set; }
}