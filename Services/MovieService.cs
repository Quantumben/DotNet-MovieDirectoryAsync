using MovieDirectoryAsync.DTOs;
using MovieDirectoryAsync.Models;
using MovieDirectoryAsync.Repositories;

namespace MovieDirectoryAsync.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _repository;

        public MovieService(IMovieRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Movie>> GetAllAsync(string? searchTerm = null)
        {
            return await _repository.GetAllAsync(
                searchTerm?.Trim());
        }

        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAsync(MovieInput input)
        {
            var movie = new Movie
            {
                Title = input.Title.Trim(),
                Genre = input.Genre.Trim(),
                ReleaseYear = input.ReleaseYear,
                Description = input.Description.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(movie);
        }

        public async Task<bool> UpdateAsync(int id, MovieInput input)
        {
            var movie = new Movie
            {
                Id = id,
                Title = input.Title.Trim(),
                Genre = input.Genre.Trim(),
                ReleaseYear = input.ReleaseYear,
                Description = input.Description.Trim()
            };

            return await _repository.UpdateAsync(movie);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}