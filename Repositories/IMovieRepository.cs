using MovieDirectoryAsync.Models;

namespace MovieDirectoryAsync.Repositories
{
    public interface IMovieRepository
    {
        Task<List<Movie>> GetAllAsync(
            string? searchTerm = null);

        Task<Movie?> GetByIdAsync(int id);

        Task AddAsync(Movie movie);

        Task<bool> UpdateAsync(Movie movie);

        Task<bool> DeleteAsync(int id);
    }
}