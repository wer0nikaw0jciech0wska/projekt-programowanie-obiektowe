using Microsoft.EntityFrameworkCore;
using project.Movies;

namespace project.database;

public class moviesDB: DbContext
{
    public moviesDB(DbContextOptions options) : base(options)
    {
    }
    
    public DbSet<Movie> Movies { get; set; }
    public DbSet<MyCollection>  MyCollection { get; set; }
    public DbSet<WantToWatch> WantToWatch { get; set; }
}