using System.Data;
using System.Data.Common;
using Warehouse.Repository.Interfaces;
using Warehouse.Repository.Repositories;

namespace Warehouse.Repository.UnitOfWork;

public sealed class UnitOfWork(DbConnection connection) : IUnitOfWork
{
    private readonly DbConnection _connection = connection ?? throw new ArgumentNullException(nameof(connection));
    private DbTransaction? _transaction;
    private bool _disposed;

    #region Repository Fields
    private Lazy<CategoryRepository>? _categoryRepository;
    private Lazy<CityRepository>? _cityRepository;
    private Lazy<ContractRepository>? _contractRepository;
    private Lazy<ContractDetailRepository>? _contractDetailRepository;
    private Lazy<ContractStatusRepository>? _contractStatusRepository;
    private Lazy<CustomerRepository>? _customerRepository;
    private Lazy<EmployeeRepository>? _employeeRepository;
    private Lazy<LegalCustomerRepository>? _legalCustomerRepository;
    private Lazy<LoginHistoryRepository>? _loginHistoryRepository;
    private Lazy<PermissionRepository>? _permissionRepository;
    private Lazy<PhysicalCustomerRepository>? _physicalCustomerRepository;
    private Lazy<ProductRepository>? _productRepository;
    private Lazy<RegionRepository>? _regionRepository;
    private Lazy<RoleRepository>? _roleRepository;
    private Lazy<StorageDetailRepository>? _storageDetailRepository;
    private Lazy<StorageRepository>? _storageRepository;
    private Lazy<StorageStatusRepository>? _storageStatusRepository;
    private Lazy<UserRepository>? _userRepository;
    #endregion

    #region Repository Properties
    public ICategoryRepository CategoryRepository => (_categoryRepository ??= new Lazy<CategoryRepository>(() 
            => new CategoryRepository(_connection, CurrentTransaction))).Value;
    public ICityRepository CityRepository => (_cityRepository ??= new Lazy<CityRepository>(() 
            => new CityRepository(_connection, CurrentTransaction))).Value;
    public IContractRepository Contracts => (_contractRepository ??= new Lazy<ContractRepository>(() 
            => new ContractRepository(_connection, CurrentTransaction))).Value;
    public IContractDetailRepository ContractDetails => (_contractDetailRepository ??= new Lazy<ContractDetailRepository>(() 
            => new ContractDetailRepository(_connection, CurrentTransaction))).Value;
    public IContractStatusRepository ContractStatuses => (_contractStatusRepository ??= new Lazy<ContractStatusRepository>(() 
            => new ContractStatusRepository(_connection, CurrentTransaction))).Value;
    public ICustomerRepository Customers => (_customerRepository ??= new Lazy<CustomerRepository>(() 
            => new CustomerRepository(_connection, CurrentTransaction))).Value;
    public IEmployeeRepository Employees => (_employeeRepository ??= new Lazy<EmployeeRepository>(() 
            => new EmployeeRepository(_connection, CurrentTransaction))).Value;
    public ILegalCustomerRepository LegalCustomers => (_legalCustomerRepository ??= new Lazy<LegalCustomerRepository>(() 
            => new LegalCustomerRepository(_connection, CurrentTransaction))).Value;
    public ILoginHistoryRepository LoginHistories => (_loginHistoryRepository ??= new Lazy<LoginHistoryRepository>(() 
            => new LoginHistoryRepository(_connection, CurrentTransaction))).Value;
    public IPermissionRepository Permissions => (_permissionRepository ??= new Lazy<PermissionRepository>(() 
            => new PermissionRepository(_connection, CurrentTransaction))).Value;
    public IPhysicalCustomerRepository PhysicalCustomers => (_physicalCustomerRepository ??= new Lazy<PhysicalCustomerRepository>(() 
            => new PhysicalCustomerRepository(_connection, CurrentTransaction))).Value;
    public IProductRepository Products => (_productRepository ??= new Lazy<ProductRepository>(() 
            => new ProductRepository(_connection, CurrentTransaction))).Value;
    public IRegionRepository Regions => (_regionRepository ??= new Lazy<RegionRepository>(() 
            => new RegionRepository(_connection, CurrentTransaction))).Value;
    public IRoleRepository Roles => (_roleRepository ??= new Lazy<RoleRepository>(() 
            => new RoleRepository(_connection, CurrentTransaction))).Value;
    public IStorageDetailRepository StorageDetails => (_storageDetailRepository ??= new Lazy<StorageDetailRepository>(() 
            => new StorageDetailRepository(_connection, CurrentTransaction))).Value;
    public IStorageRepository Storages => (_storageRepository ??= new Lazy<StorageRepository>(() 
            => new StorageRepository(_connection, CurrentTransaction))).Value;
    public IStorageStatusRepository StorageStatuses => (_storageStatusRepository ??= new Lazy<StorageStatusRepository>(() 
            => new StorageStatusRepository(_connection, CurrentTransaction))).Value;
    public IUserRepository Users => (_userRepository ??= new Lazy<UserRepository>(() 
            => new UserRepository(_connection, CurrentTransaction))).Value;

    public ICityRepository Cities => throw new NotImplementedException();
    #endregion

    public void BeginTransaction()
    {
        _transaction ??= _connection.BeginTransaction(IsolationLevel.ReadCommitted);
    }

    public void CloseTransaction()
    {
        if (_transaction != null)
        {
            _transaction.Dispose();
            _transaction = null!;
        }
    }

    public Task SaveChangesAsync()
    {
        var transaction = CurrentTransaction() ?? throw new InvalidOperationException("No active transaction. Please call BeginTransaction() before saving changes.");
        transaction.Commit();

        return Task.CompletedTask;
    }

    public Task RollbackAsync()
    {
        var transaction = CurrentTransaction() ?? throw new InvalidOperationException("No active transaction. Please call BeginTransaction() before rolling back changes.");
        transaction.Rollback();

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        if (_disposed) 
            return;
        _disposed = true;
        
        if (_transaction != null)
        {
            _transaction.Dispose();
            _transaction = null!;
        }
    }

    private DbTransaction? CurrentTransaction() => _transaction;

    DbTransaction? IUnitOfWork.CurrentTransaction()
    {
        return CurrentTransaction();
    }
}