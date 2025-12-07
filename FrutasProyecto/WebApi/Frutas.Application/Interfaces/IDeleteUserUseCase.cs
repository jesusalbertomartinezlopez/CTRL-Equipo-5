namespace Frutas.Application.Interfaces
{
    public interface IDeleteUserUseCase
    {
        Task ExecuteAsync(int id);
    }
}
