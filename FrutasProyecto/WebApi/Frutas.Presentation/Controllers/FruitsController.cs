using Microsoft.AspNetCore.Mvc;
using Frutas.Application.Interfaces; // Para la interfaz del Caso de Uso
using Microsoft.AspNetCore.Authorization;
namespace Frutas.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FruitsController : ControllerBase
    {
        private readonly IGetAllFruitsQuery _getAllFruitsQuery;

        // Inyectar el Caso de Uso, no el Repositorio
        public FruitsController(IGetAllFruitsQuery getAllFruitsQuery) 
        {
            _getAllFruitsQuery = getAllFruitsQuery;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // Delegación pura: el controlador solo llama a la lógica de negocio.
            var fruits = await _getAllFruitsQuery.ExecuteAsync();
            return Ok(fruits);
        }
        
        // Endpoint de ejemplo restringido a rol 'Admin'
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] Frutas.Presentation.Models.Requests.CreateFruitRequest request)
        {
            // Implementación mínima: en un diseño completo llamaríamos a un UseCase para crear la entidad.
            // Por ahora devolvemos un mensaje de éxito y simulamos async para mantener la firma.
            await Task.CompletedTask;
            return Ok(new { Message = "Fruta creada con éxito. (Solo Admin puede hacer esto)", Fruit = request });
        }
        
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            // En implementación completa llamaríamos a IDeleteFruitUseCase o al repositorio.
            await Task.CompletedTask;
            return NoContent();
        }
        
        // ... (otros métodos, también deberían usar Use Cases)
    }
}