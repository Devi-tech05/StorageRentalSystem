using Microsoft.Data.SqlClient;
using System.Data;
using Warehouse.DTO.Main;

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

        [Test]

        public async Task SearchAsyncRecords()
        {
            if (_connection != null)
            {
                // Arrange
                var repository = new Warehouse.Repository.CategoryRepository(_connection);
                var categories = new List<CategoryDto>();
                // Act
                await foreach (var c in repository.GetAllAsync(cn => cn.CategoryName == "Food"))
                {
                    categories.Add(c);
                }
                // Assert
                Assert.IsTrue(categories.Count > 0);
            }
        }

        [Test]
        public void InsertRecord()
        {
            if (_connection != null)
            {
                // Arrange
                var repository = new Warehouse.Repository.CategoryRepository(_connection);
                var category = new CategoryDto
                {
                    CategoryName = "Test2",
                    CreateDate = null
                };
                // Act
                var id = repository.Insert(category);
                // Assert
                Assert.IsTrue(id > 0);
            }
        }
    }
}