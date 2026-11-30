using Microsoft.EntityFrameworkCore;
using MovieDirectory.Models;

namespace MovieDirectory.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
    {
    }

    public DbSet<Movie> Movies => Set<Movie>();
}