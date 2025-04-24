

using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;

namespace DottiWebAPI.Context
{
    public class DapperContext
    {
        private readonly IConfiguration _configuration;
        private readonly string? _connectionString;
        private readonly string? _MariaDBconnectionString;
        public DapperContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DbConnection");
            _MariaDBconnectionString = _configuration.GetConnectionString("MariaDbConnection");
        }

        public SqlConnection CreateConnection()
        => new SqlConnection(_connectionString);

        public MySqlConnection MariaDBConnection()
        => new MySqlConnection(_MariaDBconnectionString);
    }
}
