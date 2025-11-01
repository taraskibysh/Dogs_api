namespace Dogs.DAL.Repositories;

public interface IUnitOfWork
{
    IDogRepository Dogs { get; }
    Task<int> SaveAsync();
}