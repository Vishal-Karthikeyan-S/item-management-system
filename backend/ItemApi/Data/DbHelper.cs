using Microsoft.Data.SqlClient;

namespace ItemApi.Data
{
    public class DbHelper
    {
        private readonly string _conn;

        public DbHelper(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection")
                ?? throw new Exception("Connection string NULL");
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_conn);
        }
    }
}