namespace Warehouse.DTO.Main;

public class LegalCustomerDto
{
    public int? CustomerId { get; set; }
    public required string Name { get; set; }
    public required string Address { get; set; }  
}
