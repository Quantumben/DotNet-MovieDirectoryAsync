using Microsoft.EntityFrameworkCore;
using MovieDirectoryAsync.Models;

namespace MovieDirectoryAsync.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
        }

        public DbSet<Movie> Movies => Set<Movie>();
    }
}