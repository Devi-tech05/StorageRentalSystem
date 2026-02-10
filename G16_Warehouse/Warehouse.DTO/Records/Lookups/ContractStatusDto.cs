namespace Warehouse.DTO.Records.Lookups;

public class ContractStatusDto
{
    public byte ContractStatusId { get; set; }
    public string Name { get; set; } = null!;
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }
    public bool IsDeleted { get; set; }
}