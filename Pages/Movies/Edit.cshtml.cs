using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieDirectoryAsync.DTOs;
using MovieDirectoryAsync.Services;

namespace MovieDirectoryAsync.Pages.Movies;

public class EditModel : PageModel
{
    private readonly IMovieService _movieService;

    public EditModel(IMovieService movieService)
    {
        _movieService = movieService;
    }

    [BindProperty]
    public MovieInput Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var movie = await _movieService.GetByIdAsync(id);

        if (movie == null)
        {
            return NotFound();
        }

        Input = new MovieInput
        {
            Title = movie.Title,
            Genre = movie.Genre,
            ReleaseYear = movie.ReleaseYear,
            Description = movie.Description
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        bool updated = await _movieService
            .UpdateAsync(id, Input);

        if (!updated)
        {
            return NotFound();
        }

        TempData["SuccessMessage"] = "Movie updated successfully!";
        // TempData allows us to pass temporary information between requests.
        return RedirectToPage("Index");
    }
}