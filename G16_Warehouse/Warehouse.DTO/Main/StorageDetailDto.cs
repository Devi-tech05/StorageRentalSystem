namespace Warehouse.DTO.Main;

public sealed class StorageDetailDto
{
    public int StorageDetailId { get; set; }
    public int? ContractDetailId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
