using System.Data.Common;
using Warehouse.Repository.Interfaces;

namespace Warehouse.Repository.UnitOfWork;

public interface IUnitOfWork : IDisposable
{
    ICategoryRepository CategoryRepository { get; }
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

    DbTransaction? CurrentTransaction();
    void BeginTransaction();
    void CloseTransaction();
    Task SaveChangesAsync();
    Task RollbackAsync();
}