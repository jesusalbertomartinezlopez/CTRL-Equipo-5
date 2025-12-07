using Frutas.Domain.Entities;

namespace Frutas.Domain.Interfaces
{
    public interface IFruitRepository
    {
        Task<List<Fruit>> GetAllAsync();
        Task AddAsync(Fruit fruit);
        Task<Fruit?> GetByIdAsync(int id);
    }
}