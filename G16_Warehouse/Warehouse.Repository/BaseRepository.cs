using Dapper;
using System.Data;
using System.Data.Common;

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
            _entityPluralName = Extension.MyRepoTools.GetTableName<T>();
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
            var procedure = $"udp_Insert{_entityName}";
            var properties = typeof(T).GetProperties();
            var parameters = new DynamicParameters();

            foreach (var property in properties)
            {
                parameters.Add($"@{property.Name}", property.GetValue(entity));
            }

            parameters.Add($"{_entityName}Id", direction: ParameterDirection.Output);
            _connection.Execute(procedure, parameters, commandType: CommandType.StoredProcedure);

            return parameters.Get<int>($"{_entityName}Id");
        }
    }
}
