using Microsoft.Data.SqlClient;
using System.Data;

namespace Warehouse.Test
{
    public class Tests
    {
        private SqlConnection? _connection;
        private readonly string _connectionString = "server=BESODE-NOTE; database=Warehouse.Database; Integrated Security=true; TrustServerCertificate=true";
        [SetUp]
        public void Setup()
        {
            _connection = new SqlConnection(_connectionString);
            _connection.Open();
        }

        [TearDown]
        public void TearDown()
        {
            if (_connection != null)
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();

                _connection.Dispose();
            }
        }

        [Test]
        public void Test1()
        {
            if(_connection != null)
            {
                // Arrange
                var repository = new Warehouse.Repository.CategoryRepository(_connection);
                // Act
                var categories = repository.Search(category => category.CategoryName == "Food").ToList();
                // Assert
                Assert.IsNotNull(categories);
                Assert.IsTrue(categories.Count > 0);
            }
        }
    }
}