using System.Data;
using Microsoft.Data.Sqlite;
using Frutas.Infrastructure.Interfaces;

namespace Frutas.UnitTests.Infrastructure
{
    public class TestSqliteConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;
        // No shared connection: use in-memory shared cache via connection string

        public TestSqliteConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Create a new open connection. When using 'Mode=Memory;Cache=Shared' in the
        // connection string, multiple connections can see the same in-memory DB.
        public IDbConnection CreateConnection()
        {
            var conn = new SqliteConnection(_connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "PRAGMA foreign_keys = ON;";
            cmd.ExecuteNonQuery();
            return conn;
        }
    }
}
