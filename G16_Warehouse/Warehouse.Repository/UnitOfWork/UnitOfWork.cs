using System.Data.Common;
using System.Runtime.CompilerServices;
using Warehouse.Repository.Interfaces;
using Warehouse.Repository.Repositories;

namespace Warehouse.Repository.UnitOfWork;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly DbConnection _connection;
    private DbTransaction? _transaction;
    private bool _disposed;

    #region Repository Fields

    private readonly Lazy<CategoryRepository> _categoryRepository;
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

    public UnitOfWork(DbConnection connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        _categoryRepository = new Lazy<CategoryRepository>(() => new CategoryRepository(_connection, GetCurrentTransaction));
    }

    #region Repository Properties

    public ICategoryRepository CategoryRepository => _categoryRepository.Value;

    public ICityRepository Cities => (_cityRepository ??= new Lazy<CityRepository>(()
            => new CityRepository(_connection, GetCurrentTransaction))).Value;
    public IContractRepository Contracts => (_contractRepository ??= new Lazy<ContractRepository>(()
            => new ContractRepository(_connection, GetCurrentTransaction))).Value;
    public IContractDetailRepository ContractDetails => (_contractDetailRepository ??= new Lazy<ContractDetailRepository>(()
            => new ContractDetailRepository(_connection, GetCurrentTransaction))).Value;
    public IContractStatusRepository ContractStatuses => (_contractStatusRepository ??= new Lazy<ContractStatusRepository>(()
            => new ContractStatusRepository(_connection, GetCurrentTransaction))).Value;
    public ICustomerRepository Customers => (_customerRepository ??= new Lazy<CustomerRepository>(()
            => new CustomerRepository(_connection, GetCurrentTransaction))).Value;
    public IEmployeeRepository Employees => (_employeeRepository ??= new Lazy<EmployeeRepository>(()
            => new EmployeeRepository(_connection, GetCurrentTransaction))).Value;
    public ILegalCustomerRepository LegalCustomers => (_legalCustomerRepository ??= new Lazy<LegalCustomerRepository>(()
            => new LegalCustomerRepository(_connection, GetCurrentTransaction))).Value;
    public ILoginHistoryRepository LoginHistories => (_loginHistoryRepository ??= new Lazy<LoginHistoryRepository>(()
            => new LoginHistoryRepository(_connection, GetCurrentTransaction))).Value;
    public IPermissionRepository Permissions => (_permissionRepository ??= new Lazy<PermissionRepository>(()
            => new PermissionRepository(_connection, GetCurrentTransaction))).Value;
    public IPhysicalCustomerRepository PhysicalCustomers => (_physicalCustomerRepository ??= new Lazy<PhysicalCustomerRepository>(()
            => new PhysicalCustomerRepository(_connection, GetCurrentTransaction))).Value;
    public IProductRepository Products => (_productRepository ??= new Lazy<ProductRepository>(()
            => new ProductRepository(_connection, GetCurrentTransaction))).Value;
    public IRegionRepository Regions => (_regionRepository ??= new Lazy<RegionRepository>(()
            => new RegionRepository(_connection, GetCurrentTransaction))).Value;
    public IRoleRepository Roles => (_roleRepository ??= new Lazy<RoleRepository>(()
            => new RoleRepository(_connection, GetCurrentTransaction))).Value;
    public IStorageDetailRepository StorageDetails => (_storageDetailRepository ??= new Lazy<StorageDetailRepository>(()
            => new StorageDetailRepository(_connection, GetCurrentTransaction))).Value;
    public IStorageRepository Storages => (_storageRepository ??= new Lazy<StorageRepository>(()
            => new StorageRepository(_connection, GetCurrentTransaction))).Value;
    public IStorageStatusRepository StorageStatuses => (_storageStatusRepository ??= new Lazy<StorageStatusRepository>(()
            => new StorageStatusRepository(_connection, GetCurrentTransaction))).Value;
    public IUserRepository Users => (_userRepository ??= new Lazy<UserRepository>(()
            => new UserRepository(_connection, GetCurrentTransaction))).Value;

    #endregion

    public void BeginTransaction()
    {
        if (_transaction != null)
            throw new InvalidOperationException("A transaction is already in progress.");
        _transaction = _connection.BeginTransaction();
    }

    public void CommitTransaction() => HandleTransaction(() => _transaction?.Commit());

    public void RollbackTransaction() => HandleTransaction(() => _transaction?.Rollback());

    public void Dispose()
    {
        if (_disposed)
            return;

        _transaction?.Dispose();
        _disposed = true;
    }

    private void HandleTransaction(Action action)
    {
        if (_transaction == null)
            throw new InvalidOperationException("No active transaction.");
        action();
        _transaction.Dispose();
        _transaction = null;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private DbTransaction? GetCurrentTransaction() => _transaction;
}