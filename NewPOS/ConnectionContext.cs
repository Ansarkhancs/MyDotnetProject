using Microsoft.Data.SqlClient;
using System.Data;

namespace NewPOS
{
    public class ConnectionContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public ConnectionContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("SqlConnection");

        }

        public IDbConnection CreateConnection()
            => new SqlConnection(_connectionString);
    }

}
