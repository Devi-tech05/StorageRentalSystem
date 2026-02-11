namespace Warehouse.DTO.Records.Main;

public class EmployeeDto
{
    public int EmployeeId { get; set; }
    public required string PersonalId { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime? UpdateDate { get; set; }
    public bool IsDeleted { get; set; }
}
