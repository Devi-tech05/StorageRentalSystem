using System.Data.Common;
using Humanizer;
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
            _entityPluralName = _entityName.Pluralize();
        }

        public T? Get(object id)
        {
            var sql = $"SELECT * FROM {_entityPluralName} WHERE {_entityName}Id = @Id";
            return _connection.QueryFirstOrDefault<T>(sql, new { CategoryId = id });
        }

        public IEnumerable<T>? FilterBy(string rowName, object value)
        {
            var sql = $"SELECT * FROM {_entityPluralName} WHERE {rowName} = @Value";

            return _connection.Query<T>(sql, new { Value = value });
        }

        public int Insert(T entity)
        {
            Console.WriteLine(typeof(T).GetProperties());
            return 0;
        }
    }
}
