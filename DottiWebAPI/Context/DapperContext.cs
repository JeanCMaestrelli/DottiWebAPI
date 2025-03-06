

using Microsoft.Data.SqlClient;

namespace DottiWebAPI.Context
{
    public class DapperContext
    {
        private readonly IConfiguration _configuration;
        private readonly string? _connectionString;
        public DapperContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DbConnection");
        }

        public SqlConnection CreateConnection()
        => new SqlConnection(_connectionString);
    }
}
