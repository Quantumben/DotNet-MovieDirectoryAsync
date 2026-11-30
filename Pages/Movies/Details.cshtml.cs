using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieDirectoryAsync.Models;
using MovieDirectoryAsync.Services;

namespace MovieDirectoryAsync.Pages.Movies;

public class DetailsModel : PageModel
{
    private readonly IMovieService _movieService;

    public DetailsModel(IMovieService movieService)
    {
        _movieService = movieService;
    }

    public Movie Movie { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var movie = await _movieService.GetByIdAsync(id);

        if (movie == null)
        {
            return NotFound();
        }

        Movie = movie;

        return Page();
    }
}