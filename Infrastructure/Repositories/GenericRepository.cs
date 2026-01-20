using CodeShowcase.Core.Interfaces;
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace CodeShowcase.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly IDbTransaction _transaction;
        private readonly string _tableName;

        public GenericRepository(IDbTransaction transaction)
        {
            _transaction = transaction;
            _tableName = typeof(T).Name; // Assumes table name matches class name
        }

        protected IDbConnection Connection => _transaction.Connection;

        public async Task<T> GetByIdAsync(int id)
        {
            var sql = $"SELECT * FROM {_tableName} WHERE Id = @Id";
            return await Connection.QuerySingleOrDefaultAsync<T>(sql, new { Id = id }, _transaction);
        }

        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            var sql = $"SELECT * FROM {_tableName}";
            var result = await Connection.QueryAsync<T>(sql, transaction: _transaction);
            return result.ToList();
        }

        public async Task<int> AddAsync(T entity)
        {
            var insertQuery = GenerateInsertQuery();
            return await Connection.ExecuteAsync(insertQuery, entity, _transaction);
        }

        public async Task<int> UpdateAsync(T entity)
        {
            var updateQuery = GenerateUpdateQuery();
            return await Connection.ExecuteAsync(updateQuery, entity, _transaction);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var sql = $"DELETE FROM {_tableName} WHERE Id = @Id";
            return await Connection.ExecuteAsync(sql, new { Id = id }, _transaction);
        }

        private string GenerateInsertQuery()
        {
            var insertQuery = new System.Text.StringBuilder($"INSERT INTO {_tableName} ");
            insertQuery.Append("(");

            var properties = GenerateListOfProperties(GetProperties);
            properties.ForEach(prop => { insertQuery.Append($"[{prop}],"); });

            insertQuery
                .Remove(insertQuery.Length - 1, 1)
                .Append(") VALUES (");

            properties.ForEach(prop => { insertQuery.Append($"@{prop},"); });

            insertQuery
                .Remove(insertQuery.Length - 1, 1)
                .Append(")");

            return insertQuery.ToString();
        }

        private string GenerateUpdateQuery()
        {
            var updateQuery = new System.Text.StringBuilder($"UPDATE {_tableName} SET ");
            var properties = GenerateListOfProperties(GetProperties);

            properties.ForEach(property =>
            {
                if (!property.Equals("Id"))
                {
                    updateQuery.Append($"{property}=@{property},");
                }
            });

            updateQuery.Remove(updateQuery.Length - 1, 1); // Remove last comma
            updateQuery.Append(" WHERE Id=@Id");

            return updateQuery.ToString();
        }

        private IEnumerable<PropertyInfo> GetProperties => typeof(T).GetProperties();

        private static List<string> GenerateListOfProperties(IEnumerable<PropertyInfo> listOfProperties)
        {
            return (from prop in listOfProperties
                    let attributes = prop.GetCustomAttributes(typeof(NotMappedAttribute), false)
                    where attributes.Length <= 0
                    select prop.Name).ToList();
        }
    }
}
