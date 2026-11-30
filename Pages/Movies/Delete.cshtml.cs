using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieDirectoryAsync.Models;
using MovieDirectoryAsync.Services;

namespace MovieDirectoryAsync.Pages.Movies;

public class DeleteModel : PageModel
{
    private readonly IMovieService _movieService;

    public DeleteModel(IMovieService movieService)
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

    public async Task<IActionResult> OnPostAsync(int id)
    {
        bool deleted =
            await _movieService.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Movie deleted successfully!";
 // TempData allows us to pass temporary information between requests.
        return RedirectToPage("Index");
    }
}