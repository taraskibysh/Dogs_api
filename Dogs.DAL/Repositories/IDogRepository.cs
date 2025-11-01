using Dogs.DAL.Models;

namespace Dogs.DAL.Repositories;

public interface IDogRepository
{

    public Task<Dog> CreateDogAsync(Dog dog);

    public List<Dog> GetDogsAsync();

}