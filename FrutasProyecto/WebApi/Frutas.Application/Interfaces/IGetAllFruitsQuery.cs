namespace Frutas.Application.Interfaces
{
    // Usamos el patrón Query para operaciones de lectura
    public interface IGetAllFruitsQuery
    {
        Task<List<Frutas.Domain.Entities.Fruit>> ExecuteAsync();
    }
}