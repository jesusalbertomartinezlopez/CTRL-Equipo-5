using Frutas.Application.Interfaces;
using Frutas.Domain.Entities;
using Frutas.Domain.Interfaces;
using Frutas.Domain.Services;

namespace Frutas.Application.UseCases
{
    public class CreateUserUseCase : ICreateUserUseCase
    {
        private readonly IUserRepository _userRepository;

        public CreateUserUseCase(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> ExecuteAsync(User user)
        {
            // Hash password before persisting
            if (!string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                user.PasswordHash = PasswordHasher.HashPassword(user.PasswordHash);
            }

            await _userRepository.AddUserAsync(user);
            return user;
        }
    }
}
