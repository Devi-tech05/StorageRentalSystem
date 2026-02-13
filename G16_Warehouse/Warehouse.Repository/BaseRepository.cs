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
            _entityName = typeof(T).Name.Replace("Dto", string.Empty);
            _entityPluralName = Extension.MyRepoTools.GetTableName<T>();
        }
        public virtual T? Get(object id)
        {
            ArgumentException.ThrowIfNullOrEmpty(id?.ToString(), nameof(id));

            var sql = $"SELECT * FROM {_entityPluralName} WHERE {_entityName}Id = @Id";
            return _connection.QueryFirstOrDefault<T>(sql, new { CategoryId = id });
        }

        public virtual IEnumerable<T>? FilterBy(string rowName, object value)
        {
            ArgumentException.ThrowIfNullOrEmpty(rowName, nameof(rowName));

            var sql = $"SELECT * FROM {_entityPluralName} WHERE {rowName} = @Value";
            return _connection.Query<T>(sql, new { Value = value });
        }

        public virtual int Insert(T entity)
        {
            if (entity == null) return -1;

            var procedure = $"udp_Insert{_entityName}";
            var properties = typeof(T).GetProperties();
            var parameters = new DynamicParameters();

            foreach (var property in properties)
            {
                var val = property.GetValue(entity);

                if (val == null) continue;

                if (val is string s && string.IsNullOrWhiteSpace(s)) continue;

                parameters.Add($"@{property.Name}", val);
            }

            parameters.Add($"@{_entityName}Id", dbType: DbType.Int32, direction: ParameterDirection.Output);
            _connection.Execute(procedure, parameters, commandType: CommandType.StoredProcedure);

            return parameters.Get<int>($"@{_entityName}Id");
        }

        public virtual void Delete(object id) =>
            _connection.Execute("udp_DeleteCategory", new { id }, commandType: CommandType.StoredProcedure);
    }
}
