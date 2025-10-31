using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using UDataBase.Mapper;

namespace UDataBase
{
    public class DataService : IDataService
    {
        private readonly IDbConnectionFactory _connectionFactory;

        // Konstruktor do DI
        public DataService(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
            SqlColumnMapperRegistration.RegisterAllWithSqlColumnAttribute(AppDomain.CurrentDomain.GetAssemblies());
        }

        // Konstruktor bez DI
        public DataService(string connectionString)
        {
            _connectionFactory = new SqlConnectionFactory(connectionString);
            SqlColumnMapperRegistration.RegisterAllWithSqlColumnAttribute(AppDomain.CurrentDomain.GetAssemblies());
        }

        public IEnumerable<T> Execute<T>(QueryDefinition<T> query)
        {
            var mappedParams = SqlParameterHelper.MapToSqlParameters(query.Parameters);

            using (var connection = _connectionFactory.CreateConnection())
            {
                return connection.Query<T>(query.Sql, mappedParams);
            }
        }

        public async Task<IEnumerable<T>> ExecuteAsync<T>(QueryDefinition<T> query)
        {
            var mappedParams = SqlParameterHelper.MapToSqlParameters(query.Parameters);

            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.QueryAsync<T>(query.Sql, mappedParams);
            }
        }
    }
}
