using Frutas.Application.Interfaces;
using Frutas.Domain.Entities;
using Frutas.Domain.Interfaces;

namespace Frutas.Application.UseCases
{
    public class GetUserByUsernameQuery : IGetUserByUsernameQuery
    {
        private readonly IUserRepository _userRepository;

        public GetUserByUsernameQuery(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> ExecuteAsync(string username)
        {
            return await _userRepository.GetByUsernameAsync(username);
        }
    }
}
