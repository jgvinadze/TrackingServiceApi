using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Data.SqlClient;

namespace TrackingServiceApi.DAL
{
    public class DapperDbConnectionFactory
    {
        private readonly string OracleConnectionString;
        private readonly string SqlServerConnectionString;

        public DapperDbConnectionFactory(IConfiguration configuration)
        {
            OracleConnectionString = configuration.GetConnectionString("OracleConnection");
            SqlServerConnectionString = configuration.GetConnectionString("IpsDbConnection");

        }

        public IDbConnection CreateOracleConnection() => new OracleConnection(OracleConnectionString) { UseHourOffsetForUnsupportedTimezone=true };

        public IDbConnection CreateSqlConnection() => new SqlConnection(SqlServerConnectionString);
    }
}
