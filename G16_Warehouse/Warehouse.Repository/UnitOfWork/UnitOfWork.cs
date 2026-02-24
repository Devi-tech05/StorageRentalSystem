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
        private bool _disposed;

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

            Categories = new CategoryRepository(_connection, _transaction);
            Cities = new CityRepository(_connection, _transaction);
            ContractDetails = new ContractDetailRepository(_connection, _transaction);
            Contracts = new ContractRepository(_connection, _transaction);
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
            if(_disposed) return;
            _disposed = true;

            _transaction.Dispose();
            _connection.Dispose();
        }
    }
}
