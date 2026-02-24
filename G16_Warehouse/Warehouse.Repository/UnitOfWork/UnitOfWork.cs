using System.Data;
using System.Data.Common;
using System.Collections.Generic;
using Warehouse.Repository.Interfaces;
using Warehouse.Repository.Repositories;

namespace Warehouse.Repository.UnitOfWork
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly DbConnection _connection;
        private readonly DbTransaction _transaction;

        public ICategoryRepository Categories { get; }
        public ICityRepository Cities { get; }
        public IContractDetailRepository ContractDetails { get; }
        public IContractRepository Contracts { get; }
        public IContractStatusRepository ContractStatuses { get; }
        public ICustomerRepository Customers { get; }
        public IEmployeeRepository Employees { get; }
        public ILegalCustomerRepository LegalCustomers { get; }
        public ILoginHistoryRepository LoginHistories { get; }
        public IPermissionRepository Permissions { get; }
        public IPhysicalCustomerRepository PhysicalCustomers { get; }
        public IProductRepository Products { get; }
        public IRegionRepository Regions { get; }
        public IRoleRepository Roles { get; }
        public IStorageDetailRepository StorageDetails { get; }
        public IStorageRepository Storages { get; }
        public IStorageStatusRepository StorageStatuses { get; }
        public IUserRepository Users { get; }

        public UnitOfWork(DbConnection connection)
        {
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));

            if (_connection.State != ConnectionState.Open)
                _connection.Open();

            _transaction = _connection.BeginTransaction();

            // For this to work correctly, your BaseRepository should use the SAME connection
            // and also the SAME transaction when executing commands.

            Categories = new CategoryRepository(_connection, transaction);
            Cities = new CityRepository(_connection);
            ContractDetails = new ContractDetailRepository(_connection);
            Contracts = new ContractRepository(_connection);
            ContractStatuses = new ContractStatusRepository(_connection);
            Customers = new CustomerRepository(_connection);
            Employees = new EmployeeRepository(_connection);
            LegalCustomers = new LegalCustomerRepository(_connection);
            LoginHistories = new LoginHistoryRepository(_connection);
            Permissions = new PermissionRepository(_connection);
            PhysicalCustomers = new PhysicalCustomerRepository(_connection);
            Products = new ProductRepository(_connection);
            Regions = new RegionRepository(_connection);
            Roles = new RoleRepository(_connection);
            StorageDetails = new StorageDetailRepository(_connection);
            Storages = new StorageRepository(_connection);
            StorageStatuses = new StorageStatusRepository(_connection);
            Users = new UserRepository(_connection);
        }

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
            _transaction.Dispose();
            _connection.Dispose();
        }
    }
}
