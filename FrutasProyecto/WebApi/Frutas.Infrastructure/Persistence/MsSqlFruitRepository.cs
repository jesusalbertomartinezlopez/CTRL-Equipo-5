using Frutas.Domain.Entities;
using Frutas.Domain.Interfaces;
using Frutas.Infrastructure.Interfaces;
using Dapper;
using System.Data;

namespace Frutas.Infrastructure.Persistence
{
    public class MsSqlFruitRepository : Frutas.Domain.Interfaces.IFruitRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public MsSqlFruitRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<List<Fruit>> GetAllAsync()
        {
            const string sql = "SELECT Id, Name, Color, Price, Stock FROM Fruits;";
            
            using (var connection = _connectionFactory.CreateConnection())
            {
                var fruits = await connection.QueryAsync<Fruit>(sql);
                return fruits.ToList();
            }
        }
        
        public async Task<Fruit?> GetByIdAsync(int id)
        {
            const string sql = "SELECT Id, Name, Color, Price, Stock FROM Fruits WHERE Id = @Id;";

            using (var connection = _connectionFactory.CreateConnection())
            {
                return await connection.QuerySingleOrDefaultAsync<Fruit>(sql, new { Id = id });
            }
        }

        public async Task AddAsync(Fruit fruit)
        {
            // Inserta y devuelve el id nuevo. Soporta SQL Server y SQLite (para tests in-memory).
            const string insertSql = "INSERT INTO Fruits (Name, Color, Price, Stock) VALUES (@Name, @Color, @Price, @Stock);";

            using (var connection = _connectionFactory.CreateConnection())
            {
                // Ejecuta la inserción
                await connection.ExecuteAsync(insertSql, new { Name = fruit.Name, Color = fruit.Color, Price = fruit.Price, Stock = fruit.Stock });

                // Obtiene el id según el proveedor
                var connType = connection.GetType().FullName ?? string.Empty;
                if (connType.Contains("Sqlite", StringComparison.OrdinalIgnoreCase))
                {
                    // SQLite: last_insert_rowid()
                    var id = await connection.ExecuteScalarAsync<long>("SELECT last_insert_rowid();");
                    fruit.Id = (int)id;
                }
                else
                {
                    // SQL Server: SCOPE_IDENTITY()
                    var id = await connection.ExecuteScalarAsync<int>("SELECT CAST(SCOPE_IDENTITY() as int);");
                    fruit.Id = id;
                }
            }
        }

        public async Task DeleteAsync(int id)
        {
            const string sql = "DELETE FROM Fruits WHERE Id = @Id;";
            using (var connection = _connectionFactory.CreateConnection())
            {
                await connection.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}