using Xunit;
using Frutas.Domain.Entities;
using Frutas.Infrastructure.Interfaces;
using Frutas.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using System.Threading.Tasks;
using System.Linq;
using Dapper.Contrib.Extensions;
using Dapper;

namespace Frutas.UnitTests.Infrastructure
{
    public class FruitRepositoryTests : System.IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly MsSqlFruitRepository _repository;
        private readonly IDbConnectionFactory _connectionFactory;

        public FruitRepositoryTests()
        {
            // Usar DB en memoria compartida entre conexiones
            var connectionString = "Data Source=:memory:;Mode=Memory;Cache=Shared";

            // Mantener una conexión persistente para que la DB en memoria no sea recolectada
            _connection = new SqliteConnection(connectionString);
            _connection.Open();

            _connectionFactory = new TestDbConnectionFactory(connectionString, _connection);

            _repository = new MsSqlFruitRepository(_connectionFactory);

            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            var createTableSql = @"
                CREATE TABLE Fruits (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Color TEXT,
                    Price REAL,
                    Stock INTEGER
                );";
            _connection.Execute(createTableSql);
        }

        [Fact]
        public async Task AddAsync_ShouldInsertFruitAndAssignId()
        {
            var newFruit = new Fruit { Name = "Mango", Color = "Amarillo", Price = 2.50M, Stock = 100 };

            await _repository.AddAsync(newFruit);

            Assert.True(newFruit.Id > 0);

            var inserted = _connection.Get<Fruit>(newFruit.Id);
            Assert.NotNull(inserted);
            Assert.Equal("Mango", inserted.Name);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllInsertedFruits()
        {
            _connection.Insert(new Fruit { Name = "Uva", Color = "Morado", Price = 5.00M, Stock = 50 });
            _connection.Insert(new Fruit { Name = "Pera", Color = "Verde", Price = 3.00M, Stock = 75 });

            var fruits = await _repository.GetAllAsync();

            Assert.Equal(2, fruits.Count);
            Assert.Contains(fruits, f => f.Name == "Uva");
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnInsertedFruit()
        {
            // Insert using repository so AddAsync assigns Id
            var fruit = new Fruit { Name = "Manzana", Color = "Rojo", Price = 1.20M, Stock = 30 };
            await _repository.AddAsync(fruit);

            var fetched = await _repository.GetByIdAsync(fruit.Id);

            Assert.NotNull(fetched);
            Assert.Equal(fruit.Id, fetched!.Id);
            Assert.Equal("Manzana", fetched.Name);
        }

        public void Dispose()
        {
            _connection.Close();
            _connection.Dispose();
        }
    }

    public class TestDbConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;
        private readonly SqliteConnection _keeper;

        public TestDbConnectionFactory(string connectionString, SqliteConnection keeper)
        {
            _connectionString = connectionString;
            _keeper = keeper;
        }

        public System.Data.IDbConnection CreateConnection()
        {
            var conn = new SqliteConnection(_connectionString);
            // No abrimos aquí explicitamente: Dapper abrirá la conexión cuando sea necesario,
            // pero podemos abrirla para mayor claridad.
            conn.Open();
            return conn;
        }
    }
}
