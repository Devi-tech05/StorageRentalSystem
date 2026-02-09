using Microsoft.Data.SqlClient;
using System.Data;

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
        public void GetAllRecords()
        {
            if (_connection != null)
            {
                // Arrange
                var repository = new Warehouse.Repository.CategoryRepository(_connection);
                // Act
                var categories = repository.GetAll(category => category.CategoryName == "Food").ToList();
                // Assert
                Assert.IsNotNull(categories);
                Assert.IsTrue(categories.Count > 0);
            }
        }

        [Test]

        public async Task SearchAsyncRecords()
        {
            if (_connection != null)
            {
                // Arrange
                var repository = new Warehouse.Repository.CategoryRepository(_connection);
                var categories = new List<Warehouse.DTO.CategoryDTO>();
                // Act
                await foreach (var c in repository.GetAllAsync(cn => cn.CategoryName == "Food"))
                {
                    categories.Add(c);
                }
                // Assert
                Assert.IsNotNull(categories);
                Assert.IsTrue(categories.Count > 0);
            }
        }
    }
}