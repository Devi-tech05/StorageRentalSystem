using Warehouse.DTO.Contracts;
using Warehouse.DTO.Customer;
using Warehouse.DTO.Enums;
using Warehouse.DTO.Locations;

namespace Warehouse.Service.Abstracts;

public interface ICustomerService
{
    public int AddCustomer(CustomerDto customer);
    public void AddPhysicalCustomer(PhysicalCustomerDto customer);
    public void AddLegalCustomer(LegalCustomerDto customer);

}