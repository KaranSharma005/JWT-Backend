using JWT_Backend.Modals;
using Microsoft.Data.SqlClient;
using Dapper;

namespace JWT_Backend.RepoHelpers
{
    public class AuthHelper
    {
        private readonly string _connectionString;
        public AuthHelper(
            IConfiguration config
        )
        {
            _connectionString = config.GetConnectionString("DefaultConnection");
        }

        public void addUser(RegisterModal user)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Execute("insert into ");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
