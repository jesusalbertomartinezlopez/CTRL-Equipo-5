using Frutas.Domain.Entities;
using Frutas.Domain.Interfaces;
using Frutas.Infrastructure.Interfaces;
using Dapper;
using System.Data;

namespace Frutas.Infrastructure.Persistence
{
    public class MsSqlUserRepository : IUserRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public MsSqlUserRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task AddUserAsync(User user)
        {
            const string sql = @"
                INSERT INTO Users (Username, PasswordHash, Role)
                VALUES (@Username, @PasswordHash, @Role);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            using (var connection = _connectionFactory.CreateConnection())
            {
                user.Id = await connection.ExecuteScalarAsync<int>(sql, user);
            }
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            const string sql = "SELECT Id, Username, PasswordHash, Role FROM Users WHERE Username = @Username;";
            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.QuerySingleOrDefaultAsync<User>(sql, new { Username = username });
            }
        }

        public async Task UpdateUserAsync(User user)
        {
            const string sql = @"
                UPDATE Users
                SET Username = @Username,
                    PasswordHash = @PasswordHash,
                    Role = @Role
                WHERE Id = @Id;";

            using (var connection = _connectionFactory.CreateConnection())
            {
                await connection.ExecuteAsync(sql, user);
            }
        }

        public async Task DeleteUserAsync(int id)
        {
            const string sql = "DELETE FROM Users WHERE Id = @Id;";
            using (var connection = _connectionFactory.CreateConnection())
            {
                await connection.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}
