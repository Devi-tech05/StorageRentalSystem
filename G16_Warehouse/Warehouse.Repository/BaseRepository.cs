using System.Data.Common;
using Dapper;

namespace Warehouse.Repository
{
    public abstract class BaseRepository<T> where T : class
    {
        protected readonly DbConnection _connection;
        private readonly string _entityName;
        private readonly string _entityPluralName;

        protected BaseRepository(DbConnection connection)
        {
            _connection = connection ?? throw new ArgumentNullException(nameof(connection));
            _entityName = typeof(T).Name.Replace("Repository", string.Empty);
            _entityPluralName = _entityName + "s";
        }

        public T? Get(object id)
        {
            var sql = $"SELECT * FROM {_entityPluralName} WHERE {_entityName}Id = @Id";
            return _connection.QueryFirstOrDefault<T>(sql, new { CategoryId = id });
        }

        public IEnumerable<T> Filter(object identity)
        {
            throw new NotImplementedException("Filter method is not implemented. Please implement it in the derived class.");
        }
    }
}
