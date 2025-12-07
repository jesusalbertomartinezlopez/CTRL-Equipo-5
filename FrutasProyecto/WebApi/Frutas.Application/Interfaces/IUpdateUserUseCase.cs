using Frutas.Domain.Entities;

namespace Frutas.Application.Interfaces
{
    public interface IUpdateUserUseCase
    {
        Task ExecuteAsync(int id, User user);
    }
}
