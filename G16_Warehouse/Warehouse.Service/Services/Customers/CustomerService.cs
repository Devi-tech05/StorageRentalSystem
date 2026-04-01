using Warehouse.DTO.Customer;
using Warehouse.DTO.Locations;
using Warehouse.Repository.UnitOfWork;
using Warehouse.Service.Abstracts;

namespace Warehouse.Service.Services.Customers
{
    internal class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _uow;

        public CustomerService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public int AddCustomer(CustomerDto customer)
        {
            int newId = _uow.CustomerRepository.Insert(customer);
            return newId;
        }
        public void AddPhysicalCustomer(PhysicalCustomerDto customer)
        {
            int newId = _uow.PhysicalCustomerRepository.Insert(customer);
        }
        public void AddLegalCustomer(LegalCustomerDto customer)
        {
            int newId = _uow.LegalCustomerRepository.Insert(customer);
        }
    }
}
