using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieDirectoryAsync.DTOs;
using MovieDirectoryAsync.Services;

namespace MovieDirectoryAsync.Pages.Movies;

public class CreateModel : PageModel
{
    private readonly IMovieService _movieService;

    public CreateModel(IMovieService movieService)
    {
        _movieService = movieService;
    }

    [BindProperty]
    public MovieInput Input { get; set; } = new();

    public void OnGet()
    {
        Input.ReleaseYear = DateTime.Now.Year;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        await _movieService.AddAsync(Input);

        TempData["SuccessMessage"] = "Movie added successfully!";
        // TempData allows us to pass temporary information between requests.

        return RedirectToPage("Index");
    }
}