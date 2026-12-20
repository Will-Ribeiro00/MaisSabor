namespace MaisSabor.Domain.Repositories;

public interface IUnitOfWork
{
    Task Commit();
}
