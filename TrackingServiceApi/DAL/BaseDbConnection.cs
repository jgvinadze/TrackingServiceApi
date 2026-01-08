using Dapper;
using System.Data;

namespace TrackingServiceApi.DAL
{
    public class BaseDbConnection
    {
        private readonly string connectionStringName;
        private DapperDbConnectionFactory connectionFactory;
        protected BaseDbConnection(DapperDbConnectionFactory _connectionFactory, string _connectionStringName)
        {
            connectionFactory = _connectionFactory;
            connectionStringName = _connectionStringName;
        }

        protected IDbConnection CreateConnection()
        {
            if (connectionStringName == "OracleConnection")
                return connectionFactory.CreateOracleConnection();
            else
                return connectionFactory.CreateSqlConnection();
        }

        protected async Task<IEnumerable<T>> QueryAsync<T>(string sqlText, object parameters = null)
        {
            using (var connection = CreateConnection())
            {
                return await connection.QueryAsync<T>(sqlText, parameters).ConfigureAwait(false);
            }
        }

        protected async Task<IEnumerable<T>> ExecStoredProcAsync<T>(string sqlText, object parameters = null)
        {
            using (var connection = CreateConnection())
            {
                return await connection.QueryAsync<T>(sqlText, parameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
            }
        }
    }
}
