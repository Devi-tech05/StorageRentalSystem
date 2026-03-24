using System.Linq.Expressions;
using Warehouse.DTO.Main;

namespace Warehouse.Service.Services;

public interface ICustomerService
{
    int RegisterLegal(CustomerDto customer, LegalCustomerDto legal);
    int RegisterPhysical(CustomerDto customer, PhysicalCustomerDto physical);
    void UpdateContact(CustomerDto customer);
    void UpdateLegal(LegalCustomerDto legal);
    void UpdatePhysical(PhysicalCustomerDto physical);
    void Delete(int customerId);

    CustomerDto? GetById(int customerId);
    LegalCustomerDto? GetLegalById(int customerId);
    PhysicalCustomerDto? GetPhysicalById(int customerId);

    // Returns customers who currently have at least one active contract
    IEnumerable<CustomerDto> GetActiveRenters();

    // Returns customers who have no contracts at all — never rented
    IEnumerable<CustomerDto> GetNeverRented();

    // Returns all contracts ever made by this customer
    IEnumerable<ContractDto> GetRentalHistory(int customerId);

    IEnumerable<CustomerDto> Load(Expression<Func<CustomerDto, bool>> expression);
}
