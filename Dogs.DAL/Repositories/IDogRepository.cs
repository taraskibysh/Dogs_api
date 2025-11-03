using Dogs.DAL.Models;
using Dogs.DAL.Parameters;

namespace Dogs.DAL.Repositories;

public interface IDogRepository
{

    public Task<Dog> CreateDogAsync(Dog dog);

    public Task<IEnumerable<Dog>> GetDogsAsync(QueryParameters parameters);

    public Task<Dog?> GetByNameAsync(string name);

}