using MovieDirectoryAsync.DTOs;
using MovieDirectoryAsync.Models;

namespace MovieDirectoryAsync.Services
{
    public interface IMovieService
    {
        Task<List<Movie>> GetAllAsync(string? searchTerm = null);

        Task<Movie?> GetByIdAsync(int id);

        Task AddAsync(MovieInput input);

        Task<bool> UpdateAsync(int id, MovieInput input);

        Task<bool> DeleteAsync(int id);
    }
}