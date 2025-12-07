using Frutas.Application.Interfaces;
using Frutas.Application.Models.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Frutas.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ILoginUseCase _loginUseCase;

        public AuthController(ILoginUseCase loginUseCase)
        {
            _loginUseCase = loginUseCase;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _loginUseCase.ExecuteAsync(request);

            if (result.IsSuccess)
            {
                // Si tiene éxito, devuelve 200 OK con el token
                return Ok(result.Value);
            }
            
            // Si falla (credenciales incorrectas), devuelve 401 Unauthorized 
            // con los errores en el cuerpo para el manejo del cliente.
            return Unauthorized(new { errors = result.Errors }); 
        }
    }
}