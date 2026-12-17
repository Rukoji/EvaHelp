// Services/IUnitOfWork.cs
namespace EvaHelp.Services
{
    public interface IUnitOfWork
    {
        Task SaveChangesAsync();
    }
}
