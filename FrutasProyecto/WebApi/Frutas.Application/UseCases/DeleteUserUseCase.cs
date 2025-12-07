using Frutas.Application.Interfaces;
using Frutas.Domain.Interfaces;

namespace Frutas.Application.UseCases
{
    public class DeleteUserUseCase : IDeleteUserUseCase
    {
        private readonly IUserRepository _userRepository;

        public DeleteUserUseCase(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task ExecuteAsync(int id)
        {
            await _userRepository.DeleteUserAsync(id);
        }
    }
}
