using Microsoft.Data.SqlClient;
using System.Data;

namespace TestesApi.Data
{
    public class DataContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connection;

        public DataContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connection = _configuration.GetConnectionString("connection");

        }

        public IDbConnection CreateConnection() => new SqlConnection(_connection);
      
    }
}
