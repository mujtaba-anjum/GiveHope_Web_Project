using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;
using Dapper;
using GiveHope.Data;

namespace GiveHope.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly DapperContext Context;

        private static readonly string TableName = typeof(T).Name + "s";

        private static readonly PropertyInfo[] Columns = typeof(T)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && p.CanWrite
                        && p.Name != "Id"
                        && p.GetCustomAttribute<NotMappedAttribute>() == null
                        && IsSimpleType(p.PropertyType))
            .ToArray();

        public Repository(DapperContext context)
        {
            Context = context;
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            using (var connection = Context.CreateConnection())
            {
                return await connection.QueryAsync<T>($"SELECT * FROM {TableName} ORDER BY Id");
            }
        }

        public virtual async Task<T> GetByIdAsync(int id)
        {
            using (var connection = Context.CreateConnection())
            {
                return await connection.QueryFirstOrDefaultAsync<T>(
                    $"SELECT * FROM {TableName} WHERE Id = @Id", new { Id = id });
            }
        }

        public virtual async Task<int> AddAsync(T entity)
        {
            var columns = Columns
                .Where(p => !(p.PropertyType == typeof(DateTime) && (DateTime)p.GetValue(entity) == default(DateTime)))
                .Select(p => p.Name)
                .ToList();

            var sql = $"INSERT INTO {TableName} ({string.Join(", ", columns)}) " +
                      $"VALUES ({string.Join(", ", columns.Select(c => "@" + c))}); " +
                      "SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (var connection = Context.CreateConnection())
            {
                return await connection.ExecuteScalarAsync<int>(sql, entity);
            }
        }

        public virtual async Task<bool> UpdateAsync(T entity)
        {
            var sql = $"UPDATE {TableName} SET " +
                      string.Join(", ", Columns.Select(p => $"{p.Name} = @{p.Name}")) +
                      " WHERE Id = @Id";

            using (var connection = Context.CreateConnection())
            {
                return await connection.ExecuteAsync(sql, entity) > 0;
            }
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            using (var connection = Context.CreateConnection())
            {
                return await connection.ExecuteAsync(
                    $"DELETE FROM {TableName} WHERE Id = @Id", new { Id = id }) > 0;
            }
        }

        public virtual async Task<int> CountAsync()
        {
            using (var connection = Context.CreateConnection())
            {
                return await connection.ExecuteScalarAsync<int>($"SELECT COUNT(*) FROM {TableName}");
            }
        }

        private static bool IsSimpleType(Type type)
        {
            type = Nullable.GetUnderlyingType(type) ?? type;
            return type.IsPrimitive || type.IsEnum
                   || type == typeof(string) || type == typeof(decimal) || type == typeof(DateTime);
        }
    }
}
