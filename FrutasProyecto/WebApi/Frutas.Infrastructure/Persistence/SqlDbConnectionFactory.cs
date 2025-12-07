using System.Data;
using Microsoft.Data.SqlClient; 
using Microsoft.Extensions.Configuration;
using Frutas.Infrastructure.Interfaces;

namespace Frutas.Infrastructure.Persistence
{
    public class SqlDbConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        public SqlDbConnectionFactory(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? throw new InvalidOperationException("DefaultConnection string not configured.");
        }

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}