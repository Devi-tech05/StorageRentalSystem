using Warehouse.DTO.Contracts;
using Warehouse.DTO.Customer;
using Warehouse.DTO.Enums;
using Warehouse.DTO.Locations;

namespace Warehouse.Service.Services;

public interface ICustomerService
{
    int Register(CustomerType type, CustomerDto customer, LegalCustomerDto? legal = null, PhysicalCustomerDto? physical = null);
    void UpdateContact(CustomerDto customer);
    void UpdateLegal(LegalCustomerDto legal);
    void UpdatePhysical(PhysicalCustomerDto physical);
    void Delete(int customerId);
    IEnumerable<CustomerDto> GetActiveRenters();
    IEnumerable<CustomerDto> GetNeverRented();
    IEnumerable<ContractDto> GetRentalHistory(int customerId);
    IEnumerable<CustomerDto> GetByType(CustomerType type);
}