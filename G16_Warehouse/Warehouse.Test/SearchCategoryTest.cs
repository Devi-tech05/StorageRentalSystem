using Microsoft.Data.SqlClient;
using System.Data;
using Warehouse.DTO.Main;
using Warehouse.Repository.UnitOfWork;

namespace Warehouse.Test
{
    public class Tests
    {
        private SqlConnection? _connection;

        private readonly string _connectionString =
            "server=BESODE-NOTE; database=Warehouse.Database; Integrated Security=true; TrustServerCertificate=true";

        [SetUp]
        public void Setup()
        {
            _connection = new SqlConnection(_connectionString);
            _connection.Open();
        }

        [TearDown]
        public void TearDown()
        {
            _connection?.Dispose();
        }

        /*[Test]
        public void InsertRecordOfProducts()
        {
            if (_connection != null)
            {
                // Arrange
                var repository = new Warehouse.Repository.ProductRepository(_connection);
                var product = new ProductDto
                {
                    CategoryId = 2,
                    Name = "Test2",
                    SKU = "98765298wqeqw470871623",
                    Description = "Tes123123t description"
                };
                // Act
                var id = repository.Insert(product);
                // Assert
                Assert.IsTrue(id > 0);
            }
        }

        [Test]
        public void InsertRecordOfRegions()
        {
            if (_connection != null)
            {
                // Arrange
                var unitOfWork = new UnitOfWork(_connection);
                var region = new RegionDto
                {
                    Name = "TestRegion"
                };
                // Act
                var id = unitOfWork.Regions.Insert(region);
                // Assert
                Assert.IsTrue(id > 0);
            }
        }

        [Test]
        public void LoadCategoriesByNameAndIsActive()
        {
            if (_connection != null)
            {
                // Arrange
                var unitOfWork = new UnitOfWork(_connection);
                // Act
                unitOfWork.BeginTransaction();
                var result = unitOfWork.CategoryRepository.Load(c => c.CategoryName == "Book");
                unitOfWork.CloseTransaction();
                // Assert
                Assert.That(result, Is.Not.Null);
            }
        }*/

        [Test]
        public void InsertRecordOfDtos()
        {
            if (_connection != null)
            {
                // Arrange
                var unitOfWork = new UnitOfWork(_connection);
                var category = new CategoryDto
                {
                    CategoryName = "TestCategory2",
                };
                var region = new RegionDto
                {
                    Name = "TestRegion2"
                };
                var employee = new EmployeeDto
                {
                    PersonalId = "123456789",
                    FirstName = "Test1",
                    LastName = "Employee",
                    Email = "asd@gmail.com",
                    Phone = "1234567890"
                };
                // Act
                unitOfWork.BeginTransaction();
                var categoryId = unitOfWork.CategoryRepository.Insert(category);
                var regionId = unitOfWork.Regions.Insert(region);
                var employeeId = unitOfWork.Employees.Insert(employee);
                unitOfWork.SaveChangesAsync().Wait();
                unitOfWork.CloseTransaction();
                // Assert
                Assert.That(categoryId, Is.GreaterThan(0));
                Assert.That(regionId, Is.GreaterThan(0));
                Assert.That(employeeId, Is.GreaterThan(0));
            }
        }

        [Test]
        public void InsertManyRecordOfDtos()
        {
            if (_connection != null)
            {
                // Arrange
                var unitOfWork = new UnitOfWork(_connection);
                // Act
                unitOfWork.BeginTransaction();
                for(int i = 40; i < 50; i++)
                {
                    var category = new CategoryDto
                    {
                        CategoryName = $"TestCategory{i}"
                    };
                    unitOfWork.CategoryRepository.Insert(category);
                }
                unitOfWork.SaveChangesAsync().Wait();
                unitOfWork.CloseTransaction();
                // Assert
                Assert.Pass();
            }
        }
    }
}