using Frutas.Domain.Entities;

namespace Frutas.Application.Interfaces
{
    public interface IGetUserByUsernameQuery
    {
        Task<User?> ExecuteAsync(string username);
    }
}
