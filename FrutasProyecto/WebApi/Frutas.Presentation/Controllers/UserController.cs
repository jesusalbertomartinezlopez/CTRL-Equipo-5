using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Frutas.Domain.Entities;
using Frutas.Application.Interfaces;

namespace Frutas.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly ICreateUserUseCase _createUser;
        private readonly IGetUserByUsernameQuery _getUserByUsername;
        private readonly IUpdateUserUseCase _updateUser;
        private readonly IDeleteUserUseCase _deleteUser;

        public UserController(
            ICreateUserUseCase createUser,
            IGetUserByUsernameQuery getUserByUsername,
            IUpdateUserUseCase updateUser,
            IDeleteUserUseCase deleteUser)
        {
            _createUser = createUser;
            _getUserByUsername = getUserByUsername;
            _updateUser = updateUser;
            _deleteUser = deleteUser;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] User user)
        {
            var created = await _createUser.ExecuteAsync(user);
            return CreatedAtAction(nameof(GetByUsername), new { username = created.Username }, created);
        }

        [HttpGet("by-username/{username}")]
        public async Task<IActionResult> GetByUsername(string username)
        {
            var user = await _getUserByUsername.ExecuteAsync(username);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] User user)
        {
            await _updateUser.ExecuteAsync(id, user);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _deleteUser.ExecuteAsync(id);
            return NoContent();
        }
    }
}
