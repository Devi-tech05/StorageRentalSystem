using System.Data;
using System.Data.Common;
using Warehouse.Repository.Interfaces;
using Warehouse.Repository.Repositories;

namespace Warehouse.Repository.UnitOfWork;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly DbConnection _connection;
    private readonly DbTransaction _transaction;
    private bool _disposed;

    private CategoryRepository? _categoryRepository;
    private CityRepository? _cityRepository;
    private Lazy<ContractRepository>? _contractRepository;

    public UnitOfWork(DbConnection connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));

        //Todo: We should not initialize transaction in constructor,
        //because we can have some operations without transaction.
        //We should initialize transaction when we need it.
        _transaction = _connection.BeginTransaction();

        InitializeRepositories();
    }

    private void InitializeRepositories()
    {
        //Categories = new CategoryRepository(_connection, _transaction);
        //Cities = new CityRepository(_connection, _transaction);

        _contractRepository = new Lazy<ContractRepository>(() => new ContractRepository(_connection, _transaction));
       
        ContractDetails = new ContractDetailRepository(_connection, _transaction);
        ContractStatuses = new ContractStatusRepository(_connection, _transaction);
        Customers = new CustomerRepository(_connection, _transaction);
        Employees = new EmployeeRepository(_connection, _transaction);
        LegalCustomers = new LegalCustomerRepository(_connection, _transaction);
        LoginHistories = new LoginHistoryRepository(_connection, _transaction);
        Permissions = new PermissionRepository(_connection, _transaction);
        PhysicalCustomers = new PhysicalCustomerRepository(_connection, _transaction);
        Products = new ProductRepository(_connection, _transaction);
        Regions = new RegionRepository(_connection, _transaction);
        Roles = new RoleRepository(_connection, _transaction);
        StorageDetails = new StorageDetailRepository(_connection, _transaction);
        Storages = new StorageRepository(_connection, _transaction);
        StorageStatuses = new StorageStatusRepository(_connection, _transaction);
        Users = new UserRepository(_connection, _transaction);
    }

    public ICategoryRepository CategoryRepository
    {
        get
        {
            if (_categoryRepository == null)
                _categoryRepository = new CategoryRepository(_connection, _transaction);
            return _categoryRepository;
        }
    }

    public ICityRepository CityRepository 
        => _cityRepository ??= new CityRepository(_connection, _transaction);

    public IContractRepository Contracts => _contractRepository!.Value;

    public IContractDetailRepository ContractDetails { get; set; }
    public IContractStatusRepository ContractStatuses { get; set; }
    public ICustomerRepository Customers { get; set; }
    public IEmployeeRepository Employees { get; set; }
    public ILegalCustomerRepository LegalCustomers { get; set; }
    public ILoginHistoryRepository LoginHistories { get; set; }
    public IPermissionRepository Permissions { get; set; }
    public IPhysicalCustomerRepository PhysicalCustomers { get; set; }
    public IProductRepository Products { get; set; }
    public IRegionRepository Regions { get; set; }
    public IRoleRepository Roles { get; set; }
    public IStorageDetailRepository StorageDetails { get; set; }
    public IStorageRepository Storages { get; set; }
    public IStorageStatusRepository StorageStatuses { get; set; }
    public IUserRepository Users { get; set; }

    public Task SaveChangesAsync()
    {
        _transaction.Commit();
        return Task.CompletedTask;
    }

    public Task RollbackAsync()
    {
        _transaction.Rollback();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        _transaction.Dispose();
    }
}