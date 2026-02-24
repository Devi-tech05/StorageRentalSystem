using Warehouse.Repository.Interfaces;

namespace Warehouse.Repository.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        ICategoryRepository Categories { get; }
        ICityRepository Cities { get; }
        IContractDetailRepository ContractDetails { get; }
        IContractRepository Contracts { get; }
        IContractStatusRepository ContractStatuses { get; }
        ICustomerRepository Customers { get; }
        IEmployeeRepository Employees { get; }
        ILegalCustomerRepository LegalCustomers { get; }
        ILoginHistoryRepository LoginHistories { get; }
        IPermissionRepository Permissions { get; }
        IPhysicalCustomerRepository PhysicalCustomers { get; }
        IProductRepository Products { get; }
        IRegionRepository Regions { get; }
        IRoleRepository Roles { get; }
        IStorageDetailRepository StorageDetails { get; }
        IStorageRepository Storages { get; }
        IStorageStatusRepository StorageStatuses { get; }
        IUserRepository Users { get; }

        Task SaveChangesAsync();
        Task RollbackAsync();
    }
}
