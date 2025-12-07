using Frutas.Application.Interfaces;
using Frutas.Domain.Entities;
using Frutas.Domain.Interfaces; // Para acceder a IFruitRepository

namespace Frutas.Application.UseCases
{
    public class GetAllFruitsQuery : IGetAllFruitsQuery
    {
        private readonly IFruitRepository _fruitRepository;

        public GetAllFruitsQuery(IFruitRepository fruitRepository)
        {
            _fruitRepository = fruitRepository;
        }

        public async Task<List<Fruit>> ExecuteAsync()
        {
            // Aquí iría cualquier lógica empresarial antes de acceder a datos (ej. permisos).
            
            return await _fruitRepository.GetAllAsync();
        }
    }
}