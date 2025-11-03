using Dogs.DAL.Enums;
using Dogs.DAL.Models;
using Microsoft.EntityFrameworkCore;


namespace Dogs.DAL.Context;

public class DogsDbContext : DbContext
{
    public DbSet<Dog> Dogs { get; set; }

    public DogsDbContext(DbContextOptions<DogsDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Dog>(entity =>
        {
            entity.ToTable("dogs");

            entity.HasKey(d => d.Id);

            entity.Property(d => d.Id)
                .ValueGeneratedOnAdd();

            entity.Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(d => d.TailLenght)
                .HasColumnType("bigint");

            entity.Property(d => d.Weight)
                .HasColumnType("bigint");

            entity.Property(d => d.Colors)
                .HasColumnType("VARCHAR(200)");
        });
    }
}