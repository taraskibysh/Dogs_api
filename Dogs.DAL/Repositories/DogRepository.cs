using Dogs.DAL.Context;
using Dogs.DAL.Enums;
using Dogs.DAL.Models;
using Dogs.DAL.Parameters;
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

    public async Task<Dog?> GetByNameAsync(string name)
    {
        var entry = await _dbContext.Dogs.FirstOrDefaultAsync(d => d.Name == name);
        return entry;
    }
    

    public async Task<IEnumerable<Dog>> GetDogsAsync(QueryParameters parameters)
    {
        var attribute = parameters.Attribute ?? "Id";
        var order = parameters.Order ?? Order.Asc;      

        var query = _dbContext.Dogs.AsQueryable();

        query = query.ApplySort(attribute, order);

        if (parameters.PageNumber != null && parameters.PageSize != null)
        {
            var pageNumber = parameters.PageNumber.Value;
            var pageSize = parameters.PageSize.Value;

            query = query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);
        }

        return await query.ToListAsync();
    }
}