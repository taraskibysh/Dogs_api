using Dogs.DAL.Context;
using Dogs.DAL.Enums;
using Dogs.DAL.Models;
using Dogs.DAL.Parameters;
using Dogs.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Dogs.Tests.Repository;

public class DogsRepositoryTests
{
    private DogsDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DogsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new DogsDbContext(options);

        context.Dogs.AddRange(
            new Dog { Id = 1, Name = "Charlie", Weight = 10, TailLenght = 20, Colors = "Black"},
            new Dog { Id = 2, Name = "Buddy", Weight = 20, TailLenght = 15, Colors = "White"},
            new Dog { Id = 3, Name = "Max", Weight = 15, TailLenght = 30, Colors = "Red"}
        );

        context.SaveChanges();
        return context;
    }

    [Fact]
    public async Task CreateDogAsync_AddsDog()
    {
        var context = CreateDbContext();
        var repo = new DogRepository(context);

        var dog = new Dog { Name = "Rocky", Weight = 25, TailLenght = 10, Colors = "White"};

        var created = await repo.CreateDogAsync(dog);
        await context.SaveChangesAsync();

        Assert.NotNull(created);
        Assert.Equal("Rocky", created.Name);
        Assert.True(created.Id > 0);
    }

    [Fact]
    public async Task GetByNameAsync_ReturnsDog_WhenExists()
    {
        var context = CreateDbContext();
        var repo = new DogRepository(context);

        var result = await repo.GetByNameAsync("Charlie");

        Assert.NotNull(result);
        Assert.Equal("Charlie", result!.Name);
    }

    [Fact]
    public async Task GetByNameAsync_ReturnsNull_WhenNotFound()
    {
        var context = CreateDbContext();
        var repo = new DogRepository(context);

        var result = await repo.GetByNameAsync("UnknownDog");

        Assert.Null(result);
    }

    [Fact]
    public async Task GetDogsAsync_ReturnsAll_WhenNoParameters()
    {
        var context = CreateDbContext();
        var repo = new DogRepository(context);

        var result = await repo.GetDogsAsync(new QueryParameters());

        Assert.Equal(3, result.Count());
    }

    [Fact]
    public async Task GetDogsAsync_SortsByName_Asc()
    {
        var context = CreateDbContext();
        var repo = new DogRepository(context);

        var result = await repo.GetDogsAsync(new QueryParameters
        {
            Attribute = "Name",
            Order = Order.Asc
        });

        var names = result.Select(x => x.Name).ToList();
        Assert.Equal(new[] { "Buddy", "Charlie", "Max" }, names);
    }

    [Fact]
    public async Task GetDogsAsync_SortsByName_Desc()
    {
        var context = CreateDbContext();
        var repo = new DogRepository(context);

        var result = await repo.GetDogsAsync(new QueryParameters
        {
            Attribute = "Name",
            Order = Order.Desc
        });

        var names = result.Select(x => x.Name).ToList();
        Assert.Equal(new[] { "Max", "Charlie", "Buddy" }, names);
    }

    [Fact]
    public async Task GetDogsAsync_AppliesPagination()
    {
        var context = CreateDbContext();
        var repo = new DogRepository(context);

        var result = await repo.GetDogsAsync(new QueryParameters
        {
            PageNumber = 2,
            PageSize = 1
        });

        Assert.Single(result);
        Assert.Equal("Buddy", result.First().Name);
    }
}