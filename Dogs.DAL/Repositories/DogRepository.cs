using Dogs.DAL.Context;
using Dogs.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Dogs.DAL.Repositories;

public class DogRepository : IDogRepository
{
    private DogsDbContext _dbContext;

    public DogRepository(DogsDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<Dog> CreateDogAsync(Dog dog)
    {
        var entry = await _dbContext.Dogs.AddAsync(dog);
        return entry.Entity;
    }
    

    public List<Dog> GetDogsAsync()
    {
        throw new NotImplementedException();
    }
}