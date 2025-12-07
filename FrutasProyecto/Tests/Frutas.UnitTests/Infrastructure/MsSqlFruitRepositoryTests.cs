using Xunit;
using Dapper;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.Sqlite;
using Frutas.Infrastructure.Persistence;
using Frutas.UnitTests.Infrastructure;
using Frutas.Domain.Entities;
using System.Linq;
using System.Collections.Generic;

namespace Frutas.UnitTests.Infrastructure
{
    public class MsSqlFruitRepositoryTests
    {
        private const string InMemoryConnection = "Data Source=InMemoryDb;Mode=Memory;Cache=Shared";

        [Fact]
        public async Task GetAllAsync_ReturnsInsertedFruits()
        {
            // Arrange
            var factory = new TestSqliteConnectionFactory(InMemoryConnection);
            using var conn = factory.CreateConnection();

            // Create table schema matching repository SELECT
            var createSql = @"
                CREATE TABLE Fruits (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Color TEXT NOT NULL,
                    Price REAL NOT NULL,
                    Stock INTEGER NOT NULL
                );";
            conn.Execute(createSql);

            // Insert sample data
            var insertSql = "INSERT INTO Fruits (Name, Color, Price, Stock) VALUES (@Name, @Color, @Price, @Stock);";
            conn.Execute(insertSql, new { Name = "Manzana", Color = "Rojo", Price = 1.23m, Stock = 10 });
            conn.Execute(insertSql, new { Name = "Banana", Color = "Amarillo", Price = 0.5m, Stock = 30 });

            // Use repository (it will open its own connection from factory)
            var repo = new MsSqlFruitRepository(factory);

            // Act
            var fruits = await repo.GetAllAsync();

            // Assert
            Assert.NotNull(fruits);
            var list = fruits.OrderBy(f => f.Name).ToList();
            Assert.Equal(2, list.Count);
            Assert.Equal("Banana", list[0].Name);
            Assert.Equal("Manzana", list[1].Name);
        }

        [Fact]
        public async Task AddAsync_InsertsAndGetAllAsync_ReturnsInsertedFruits()
        {
            // Arrange
            var factory = new TestSqliteConnectionFactory(InMemoryConnection);
            using var conn = factory.CreateConnection();

            var createSql = @"
                CREATE TABLE Fruits (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Color TEXT NOT NULL,
                    Price REAL NOT NULL,
                    Stock INTEGER NOT NULL
                );";
            conn.Execute(createSql);

            var repo = new MsSqlFruitRepository(factory);

            // Act
            await repo.AddAsync(new Fruit { Name = "Pera", Color = "Verde", Price = 0.8m, Stock = 15 });
            await repo.AddAsync(new Fruit { Name = "Uva", Color = "Morado", Price = 2.0m, Stock = 5 });

            var fruits = await repo.GetAllAsync();

            // Assert
            Assert.NotNull(fruits);
            var list = fruits.OrderBy(f => f.Name).ToList();
            Assert.Equal(2, list.Count);
            Assert.Equal("Pera", list[0].Name);
            Assert.Equal("Uva", list[1].Name);
        }
    }
}
