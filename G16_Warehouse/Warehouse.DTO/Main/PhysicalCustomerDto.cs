namespace Warehouse.DTO.Main;

public sealed class PhysicalCustomerDto
{
    public int? CustomerId { get; set; }
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string PersonalId { get; set; } = default!;
}
