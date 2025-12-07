using Frutas.Domain.Entities;

namespace Frutas.Application.Interfaces
{
    public interface ICreateUserUseCase
    {
        Task<User> ExecuteAsync(User user);
    }
}
