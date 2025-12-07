using Frutas.Application.Interfaces;
using Frutas.Domain.Entities;
using Frutas.Domain.Interfaces;
using Frutas.Domain.Services;

namespace Frutas.Application.UseCases
{
    public class UpdateUserUseCase : IUpdateUserUseCase
    {
        private readonly IUserRepository _userRepository;

        public UpdateUserUseCase(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task ExecuteAsync(int id, User user)
        {
            user.Id = id;
            if (!string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                user.PasswordHash = PasswordHasher.HashPassword(user.PasswordHash);
            }
            await _userRepository.UpdateUserAsync(user);
        }
    }
}
